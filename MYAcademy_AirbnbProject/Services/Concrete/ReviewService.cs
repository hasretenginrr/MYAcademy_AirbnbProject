using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;
using System.Reflection.Metadata.Ecma335;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
       
            private readonly IMongoCollection<Review> _reviewCollection;
            private readonly IMongoCollection<AppUser> _appUserCollection;
            private readonly IMapper _mapper;

            public ReviewService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
            {
                var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
                var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
                _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
                _appUserCollection= mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
                _mapper = mapper;
            }
            public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
             {
            var value= _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(value);
               }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllCitiesAsync()
        {
           var values= await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<List<ResultReviewWithAppUserDto>> GetAllReviewsWithAppUsersAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).ToListAsync();

            var userIds = reviews
                .Select(x => x.AppUserId)
                .Where(x => ObjectId.TryParse(x, out _))
                .Distinct()
                .ToList();

            var users = await _appUserCollection
                .Find(x => userIds.Contains(x.AppUserId))
                .ToListAsync();

            var values = _mapper.Map<List<ResultReviewWithAppUserDto>>(reviews);

            foreach (var item in values)
            {
                var user = users.FirstOrDefault(x => x.AppUserId == item.AppUserId);

                item.FirstName = user?.FirstName;
                item.LastName = user?.LastName;
            }

            return values;
        }






        public async Task<double> GetAverageRatingAsync()
        {
            var values= await _reviewCollection.Find(x => x.IsActive == true && x.Status == "Onaylandı").ToListAsync();
            return Math.Round(values.Average(x => x.Rating), 1);

        }

        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var lastDays = DateTime.UtcNow.AddDays(-30);
            return await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= lastDays);
        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => x.IsActive == true && x.Status == "Onaylandı");
        }

        public async Task<long> GetTotalReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => true);
        }

        public async Task<GetByIdReviewDto> GetyByIdReviewAsync(string id)
        {
            var values= await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(values);
        }

        public Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value= _mapper.Map<Review>(updateReviewDto);
            return _reviewCollection.ReplaceOneAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }
    }
}
