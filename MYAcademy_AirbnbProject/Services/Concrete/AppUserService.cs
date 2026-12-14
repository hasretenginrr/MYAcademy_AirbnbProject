using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Enums;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMapper _mapper;

        public AppUserService(MongoDbContext context, IMapper mapper)
        {
            _appUserCollection = context.AppUsers;
            _reservationCollection = context.Reservations;
            _mapper = mapper;
        }

        public async Task<List<ResultAppUserDto>> GetAllAppUsersAsync()
        {
            var users = await _appUserCollection.Find(x => true).ToListAsync();

            var stats = (await _reservationCollection.Aggregate()
                    .Match(x => x.Status != ReservationStatus.Cancelled)
                    .Group(x => x.AppUserId, g => new
                    {
                        AppUserId = g.Key,
                        ReservationCount = g.Count(),
                        CompletedStayCount = g.Sum(x => x.Status == ReservationStatus.Completed ? 1 : 0),
                        TotalSpend = g.Sum(x => x.PaymentStatus == PaymentStatus.Paid ? x.TotalPrice : 0m),
                        LastStayDate = g.Max(x => x.Status == ReservationStatus.Completed ? (DateTime?)x.CheckOutDate : null)
                    })
                    .ToListAsync())
                .ToDictionary(x => x.AppUserId);

            var values = _mapper.Map<List<ResultAppUserDto>>(users);

            foreach (var item in values)
            {
                if (!stats.TryGetValue(item.AppUserId, out var stat))
                    continue;

                item.ReservationCount = stat.ReservationCount;
                item.CompletedStayCount = stat.CompletedStayCount;
                item.TotalSpend = stat.TotalSpend;
                item.LastStayDate = stat.LastStayDate;
            }

            return values;
        }

        public async Task<UpdateAppUserDto?> GetByIdAppUserAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var value = await _appUserCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
            return value is null ? null : _mapper.Map<UpdateAppUserDto>(value);
        }

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var value = _mapper.Map<AppUser>(createAppUserDto);
            await _appUserCollection.InsertOneAsync(value);
        }

        // ReplaceOne yerine sadece düzenlenebilir alanlar güncellenir; CreatedDate korunur
        public async Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            var update = Builders<AppUser>.Update
                .Set(x => x.FirstName, updateAppUserDto.FirstName)
                .Set(x => x.LastName, updateAppUserDto.LastName)
                .Set(x => x.Email, updateAppUserDto.Email)
                .Set(x => x.PhoneNumber, updateAppUserDto.PhoneNumber)
                .Set(x => x.Country, updateAppUserDto.Country)
                .Set(x => x.IsActive, updateAppUserDto.IsActive);

            await _appUserCollection.UpdateOneAsync(x => x.AppUserId == updateAppUserDto.AppUserId, update);
        }

        public async Task DeleteAppUserAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return;

            await _appUserCollection.DeleteOneAsync(x => x.AppUserId == id);
        }
    }
}
