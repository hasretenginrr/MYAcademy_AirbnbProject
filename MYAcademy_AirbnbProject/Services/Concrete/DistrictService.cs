using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Enums;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMapper _mapper;

        public DistrictService(MongoDbContext context, IMapper mapper)
        {
            _districtCollection = context.Districts;
            _houseCollection = context.Houses;
            _reservationCollection = context.Reservations;
            _mapper = mapper;
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var districts = await _districtCollection.Find(x => true).ToListAsync();

            var houseStats = (await _houseCollection.Aggregate()
                    .Group(x => x.DistrictId, g => new
                    {
                        DistrictId = g.Key,
                        HouseCount = g.Count(),
                        AveragePrice = g.Average(x => x.PricePerNight)
                    })
                    .ToListAsync())
                .Where(x => x.DistrictId is not null)
                .ToDictionary(x => x.DistrictId);

            var reservationStats = await _reservationCollection.Aggregate()
                .Match(x => x.Status != ReservationStatus.Cancelled)
                .Group(x => x.HouseId, g => new
                {
                    HouseId = g.Key,
                    ReservationCount = g.Count(),
                    Revenue = g.Sum(x => x.PaymentStatus == PaymentStatus.Paid ? x.TotalPrice : 0m)
                })
                .ToListAsync();

            var houseDistricts = (await _houseCollection.Find(x => true)
                    .Project(x => new { x.HouseId, x.DistrictId })
                    .ToListAsync())
                .ToDictionary(x => x.HouseId, x => x.DistrictId);

            var reservationByDistrict = reservationStats
                .Where(x => x.HouseId is not null && houseDistricts.ContainsKey(x.HouseId))
                .GroupBy(x => houseDistricts[x.HouseId])
                .ToDictionary(g => g.Key, g => (Count: g.Sum(x => x.ReservationCount), Revenue: g.Sum(x => x.Revenue)));

            var values = _mapper.Map<List<ResultDistrictDto>>(districts);

            foreach (var item in values)
            {
                if (houseStats.TryGetValue(item.DistrictId, out var house))
                {
                    item.HouseCount = house.HouseCount;
                    item.AveragePrice = Math.Round(house.AveragePrice, 0);
                }

                if (reservationByDistrict.TryGetValue(item.DistrictId, out var reservation))
                {
                    item.ReservationCount = reservation.Count;
                    item.Revenue = reservation.Revenue;
                }
            }

            return values;
        }

        public async Task<UpdateDistrictDto?> GetByIdDistrictAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var value = await _districtCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync();
            return value is null ? null : _mapper.Map<UpdateDistrictDto>(value);
        }

        public async Task CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
            var value = _mapper.Map<District>(createDistrictDto);
            await _districtCollection.InsertOneAsync(value);
        }

        public async Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto)
        {
            var value = _mapper.Map<District>(updateDistrictDto);
            await _districtCollection.ReplaceOneAsync(x => x.DistrictId == updateDistrictDto.DistrictId, value);
        }

        public async Task DeleteDistrictAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return;

            await _districtCollection.DeleteOneAsync(x => x.DistrictId == id);
        }
    }
}
