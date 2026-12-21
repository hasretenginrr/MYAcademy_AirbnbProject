using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Enums;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private const int TopHouseCount = 5;

        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMapper _mapper;

        public ReviewService(MongoDbContext context, IMapper mapper)
        {
            _reviewCollection = context.Reviews;
            _appUserCollection = context.AppUsers;
            _houseCollection = context.Houses;
            _districtCollection = context.Districts;
            _mapper = mapper;
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var reviews = await _reviewCollection.Find(x => true)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();

            return await MapWithNamesAsync(reviews);
        }

        public async Task<List<ResultReviewDto>> GetApprovedReviewsByHouseAsync(string houseId)
        {
            var reviews = await _reviewCollection
                .Find(x => x.HouseId == houseId && x.Status == ReviewStatus.Approved)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();

            return await MapWithNamesAsync(reviews);
        }

        // İlişkili sorgu: ev ve müşteri adları tek seferde ($in) çekilir; silinmiş referansın adı null kalır
        private async Task<List<ResultReviewDto>> MapWithNamesAsync(List<Review> reviews)
        {
            var houseIds = ValidIds(reviews.Select(x => x.HouseId));
            var appUserIds = ValidIds(reviews.Select(x => x.AppUserId));

            var houseTitles = (await _houseCollection.Find(x => houseIds.Contains(x.HouseId)).ToListAsync())
                .ToDictionary(x => x.HouseId, x => LocalizedText.Pick(x.Title, x.TitleEn, x.TitleDe));
            var customerNames = (await _appUserCollection.Find(x => appUserIds.Contains(x.AppUserId)).ToListAsync())
                .ToDictionary(x => x.AppUserId, x => $"{x.FirstName} {x.LastName}");

            var values = _mapper.Map<List<ResultReviewDto>>(reviews);

            foreach (var item in values)
            {
                item.HouseDisplayTitle = item.HouseId is not null ? houseTitles.GetValueOrDefault(item.HouseId) : null;
                item.CustomerFullName = item.AppUserId is not null ? customerNames.GetValueOrDefault(item.AppUserId) : null;
            }

            return values;
        }

        public async Task<GetByIdReviewDto?> GetByIdReviewAsync(string id)
        {
            var value = await FindAsync(id);
            return value is null ? null : _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(value);
        }

        public async Task DeleteReviewAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return;

            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<string?> ChangeStatusAsync(string id, ReviewStatus newStatus)
        {
            var current = await FindAsync(id);
            if (current is null)
                return AppText.Get("Değerlendirme bulunamadı.");

            if (!ReviewStatusRules.CanChange(current.Status, newStatus))
                return AppText.Get("\"{0}\" durumundaki değerlendirme \"{1}\" yapılamaz.", ReviewLabels.Status(current.Status), ReviewLabels.Status(newStatus));

            await _reviewCollection.UpdateOneAsync(
                x => x.ReviewId == current.ReviewId,
                Builders<Review>.Update.Set(x => x.Status, newStatus));
            return null;
        }

        public async Task<ReviewStatisticsDto> GetStatisticsAsync()
        {
            var byRating = await _reviewCollection.Aggregate()
                .Group(x => x.Rating, g => new { Rating = g.Key, Count = g.Count() })
                .ToListAsync();

            var byStatus = await _reviewCollection.Aggregate()
                .Group(x => x.Status, g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            var last30Days = DateTime.UtcNow.AddDays(-30);
            var last30DaysCount = await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= last30Days);

            var total = byRating.Sum(x => x.Count);
            var ratingSum = byRating.Sum(x => x.Rating * x.Count);
            var positive = byRating.Where(x => x.Rating >= ReviewStatisticsDto.PositiveMinRating).Sum(x => x.Count);
            int CountOf(ReviewStatus status) => byStatus.FirstOrDefault(x => x.Status == status)?.Count ?? 0;

            return new ReviewStatisticsDto
            {
                TotalCount = total,
                ApprovedCount = CountOf(ReviewStatus.Approved),
                PendingCount = CountOf(ReviewStatus.Pending),
                HiddenCount = CountOf(ReviewStatus.Hidden),
                Last30DaysCount = (int)last30DaysCount,
                AverageRating = total == 0 ? 0 : Math.Round((double)ratingSum / total, 1),
                PositivePercent = total == 0 ? 0 : (int)Math.Round(100.0 * positive / total),
                RatingDistribution = Enumerable.Range(1, 5).Reverse()
                    .Select(r => new RatingCount(r, byRating.FirstOrDefault(x => x.Rating == r)?.Count ?? 0))
                    .ToList(),
                TopHouses = await GetTopHousesAsync()
            };
        }

        private async Task<List<TopRatedHouse>> GetTopHousesAsync()
        {
            var top = await _reviewCollection.Aggregate()
                .Match(x => x.Status == ReviewStatus.Approved)
                .Group(x => x.HouseId, g => new { HouseId = g.Key, Average = g.Average(r => r.Rating), Count = g.Count() })
                .Match(x => x.Count >= ReviewStatisticsDto.TopHouseMinReviews)
                .SortByDescending(x => x.Average)
                .ThenByDescending(x => x.Count)
                .Limit(TopHouseCount)
                .ToListAsync();

            var houseIds = ValidIds(top.Select(x => x.HouseId));
            var houses = await _houseCollection.Find(x => houseIds.Contains(x.HouseId)).ToListAsync();

            var districtIds = ValidIds(houses.Select(x => x.DistrictId));
            var districtNames = (await _districtCollection.Find(x => districtIds.Contains(x.DistrictId)).ToListAsync())
                .ToDictionary(x => x.DistrictId, x => LocalizedText.Pick(x.DistrictName, x.DistrictNameEn, x.DistrictNameDe));

            return top.Select(x =>
            {
                var house = houses.FirstOrDefault(h => h.HouseId == x.HouseId);
                var district = house?.DistrictId is not null ? districtNames.GetValueOrDefault(house.DistrictId) : null;
                var title = house is null ? null : LocalizedText.Pick(house.Title, house.TitleEn, house.TitleDe);

                return new TopRatedHouse(x.HouseId, title, district, Math.Round(x.Average, 1), x.Count);
            }).ToList();
        }

        private async Task<Review?> FindAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            return await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
        }

        private static List<string> ValidIds(IEnumerable<string?> ids) =>
            ids.Where(x => ObjectId.TryParse(x, out _)).Select(x => x!).Distinct().ToList();
    }
}
