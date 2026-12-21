using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Enums;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;

        public HouseService(MongoDbContext context, IMapper mapper)
        {
            _houseCollection = context.Houses;
            _categoryCollection = context.Categories;
            _districtCollection = context.Districts;
            _amenityCollection = context.Amenities;
            _reservationCollection = context.Reservations;
            _reviewCollection = context.Reviews;
            _mapper = mapper;
        }

        public async Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            var houses = await _houseCollection.Find(x => true)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();

            return await MapWithNamesAsync(houses);
        }

        public async Task<List<ResultHouseDto>> SearchAsync(HouseSearchFilterDto filter)
        {
            var builder = Builders<House>.Filter;

            // Ziyaretçi sadece yayındaki evleri görür; diğer koşullar sadece doluysa eklenir
            var filters = new List<FilterDefinition<House>> { builder.Eq(x => x.IsPublished, true) };

            if (ObjectId.TryParse(filter.DistrictId, out _))
                filters.Add(builder.Eq(x => x.DistrictId, filter.DistrictId));

            if (ObjectId.TryParse(filter.CategoryId, out _))
                filters.Add(builder.Eq(x => x.CategoryId, filter.CategoryId));

            if (filter.GuestCount is > 0)
                filters.Add(builder.Gte(x => x.GuestCapacity, filter.GuestCount.Value));

            // Ters girilmiş fiyat aralığı hata yerine düzeltilir 
            var (minPrice, maxPrice) = (filter.MinPrice, filter.MaxPrice);
            if (minPrice > maxPrice)
                (minPrice, maxPrice) = (maxPrice, minPrice);

            if (minPrice is > 0)
                filters.Add(builder.Gte(x => x.PricePerNight, minPrice.Value));

            if (maxPrice is > 0)
                filters.Add(builder.Lte(x => x.PricePerNight, maxPrice.Value));

            // Seçilen olanakların hepsi evde olmalı
            var amenityIds = ValidIds(filter.AmenityIds ?? new());
            if (amenityIds.Count > 0)
                filters.Add(builder.All(x => x.AmenityIds, amenityIds));

            // Müsaitlik: iki tarih de geçerliyse, aralıkta iptal edilmemiş rezervasyonu olan evler çıkarılır.
            // Çakışma koşulu ReservationService ile aynı; tarihler orada olduğu gibi UTC gece yarısı.
            if (filter.CheckIn.HasValue && filter.CheckOut.HasValue)
            {
                var checkIn = AsDate(filter.CheckIn.Value);
                var checkOut = AsDate(filter.CheckOut.Value);

                if (checkOut > checkIn)
                {
                    var busyHouseIds = await _reservationCollection
                        .Find(x => x.Status != ReservationStatus.Cancelled
                                   && x.CheckInDate < checkOut
                                   && checkIn < x.CheckOutDate)
                        .Project(x => x.HouseId)
                        .ToListAsync();

                    if (busyHouseIds.Count > 0)
                        filters.Add(builder.Nin(x => x.HouseId, busyHouseIds.Distinct()));
                }
            }

            // Puan filtresi: ortalaması yeterli evlerin Id'leri aggregation ile bulunur, sorguya $in olarak eklenir
            if (filter.MinRating is > 0)
            {
                var minRating = filter.MinRating.Value;
                var ratedIds = (await GetRatingsAsync(null))
                    .Where(x => x.Value.Average >= minRating)
                    .Select(x => x.Key)
                    .ToList();

                filters.Add(builder.In(x => x.HouseId, ratedIds));
            }

            var query = _houseCollection.Find(builder.And(filters));

            query = filter.Sort switch
            {
                HouseSortOption.PriceAsc => query.SortBy(x => x.PricePerNight),
                HouseSortOption.PriceDesc => query.SortByDescending(x => x.PricePerNight),
                HouseSortOption.Newest => query.SortByDescending(x => x.CreatedDate),
                _ => query.SortByDescending(x => x.IsFeatured).ThenByDescending(x => x.CreatedDate)
            };

            var houses = await MapWithNamesAsync(await query.ToListAsync());

            // Puan evde saklanmadığı için (yorumlardan hesaplanır) bu sıralama bellekte yapılır; yorumsuzlar sonda
            if (filter.Sort == HouseSortOption.RatingDesc)
            {
                houses = houses
                    .OrderByDescending(x => x.AverageRating.HasValue)
                    .ThenByDescending(x => x.AverageRating)
                    .ThenByDescending(x => x.ReviewCount)
                    .ToList();
            }

            return houses;
        }

        // Onaylı yorumlardan ev başına ortalama puan ve yorum sayısı ($match + $group).
        // houseIds null ise tüm evler.
        private async Task<Dictionary<string, (double Average, int Count)>> GetRatingsAsync(List<string>? houseIds)
        {
            var match = Builders<Review>.Filter.Eq(x => x.Status, ReviewStatus.Approved);
            if (houseIds is not null)
                match &= Builders<Review>.Filter.In(x => x.HouseId, houseIds);

            var groups = await _reviewCollection.Aggregate()
                .Match(match)
                .Group(x => x.HouseId, g => new { HouseId = g.Key, Average = g.Average(r => r.Rating), Count = g.Count() })
                .ToListAsync();

            return groups
                .Where(x => x.HouseId is not null)
                .ToDictionary(x => x.HouseId, x => (x.Average, x.Count));
        }

        // İlişkili sorgu: her ev için ayrı sorgu yerine, gereken kategori/bölgeler tek seferde ($in) çekilir.
        // Geçersiz Id'ler sorguya girmez; silinmiş referansın adı null kalır, hata oluşmaz.
        private async Task<List<ResultHouseDto>> MapWithNamesAsync(List<House> houses)
        {
            var categoryIds = ValidIds(houses.Select(x => x.CategoryId));
            var districtIds = ValidIds(houses.Select(x => x.DistrictId));

            var categories = await _categoryCollection.Find(x => categoryIds.Contains(x.CategoryId)).ToListAsync();
            var districts = await _districtCollection.Find(x => districtIds.Contains(x.DistrictId)).ToListAsync();

            var categoryNames = categories.ToDictionary(
                x => x.CategoryId,
                x => LocalizedText.Pick(x.CategoryName, x.CategoryNameEn, x.CategoryNameDe));
            var districtNames = districts.ToDictionary(
                x => x.DistrictId,
                x => LocalizedText.Pick(x.DistrictName, x.DistrictNameEn, x.DistrictNameDe));

            var values = _mapper.Map<List<ResultHouseDto>>(houses);
            var ratings = await GetRatingsAsync(houses.Select(x => x.HouseId).ToList());

            foreach (var item in values)
            {
                if (ratings.TryGetValue(item.HouseId, out var rating))
                {
                    item.AverageRating = Math.Round(rating.Average, 1, MidpointRounding.AwayFromZero);
                    item.ReviewCount = rating.Count;
                }

                item.CategoryDisplayName = item.CategoryId is not null ? categoryNames.GetValueOrDefault(item.CategoryId) : null;
                item.DistrictDisplayName = item.DistrictId is not null ? districtNames.GetValueOrDefault(item.DistrictId) : null;
            }

            return values;
        }

        public async Task<UpdateHouseDto?> GetByIdHouseAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            return value is null ? null : _mapper.Map<UpdateHouseDto>(value);
        }

        public async Task<ResultHouseDto?> GetPublishedHouseAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var house = await _houseCollection.Find(x => x.HouseId == id && x.IsPublished).FirstOrDefaultAsync();

            if (house is null)
                return null;

            // MapWithNamesAsync bir liste alır ve ilişkili adları doldurur; bu yüzden tek ev de listeye konur
            return (await MapWithNamesAsync(new List<House> { house })).First();
        }

        public async Task<HouseFormOptionsDto> GetFormOptionsAsync()
        {
            var categories = await _categoryCollection.Find(x => true).ToListAsync();
            var districts = await _districtCollection.Find(x => true).ToListAsync();
            var amenities = await _amenityCollection.Find(x => true).ToListAsync();

            return new HouseFormOptionsDto
            {
                Categories = categories
                    .Select(x => new HouseFormOption(x.CategoryId, LocalizedText.Pick(x.CategoryName, x.CategoryNameEn, x.CategoryNameDe), x.Icon, x.IsActive))
                    .OrderBy(x => x.Name).ToList(),
                Districts = districts
                    .Select(x => new HouseFormOption(x.DistrictId, LocalizedText.Pick(x.DistrictName, x.DistrictNameEn, x.DistrictNameDe), null, x.IsActive))
                    .OrderBy(x => x.Name).ToList(),
                Amenities = amenities
                    .Select(x => new HouseFormOption(x.AmenityId, LocalizedText.Pick(x.AmenityName, x.AmenityNameEn, x.AmenityNameDe), x.Icon, x.IsActive))
                    .OrderBy(x => x.Name).ToList()
            };
        }

        public async Task<Dictionary<string, string>> ValidateReferencesAsync(IHouseFormDto dto)
        {
            var errors = new Dictionary<string, string>();

            // Formdaki seçim elle değiştirilmiş ya da kayıt bu arada silinmiş olabilir.
            // Boş seçimi [Required] zaten yakalar; aynı alana iki mesaj düşmesin diye burada atlanır.
            if (!string.IsNullOrEmpty(dto.CategoryId))
            {
                var categoryExists = ObjectId.TryParse(dto.CategoryId, out _)
                    && await _categoryCollection.Find(x => x.CategoryId == dto.CategoryId).AnyAsync();

                if (!categoryExists)
                    errors[nameof(IHouseFormDto.CategoryId)] = AppText.Get("Seçilen kategori bulunamadı.");
            }

            if (!string.IsNullOrEmpty(dto.DistrictId))
            {
                var districtExists = ObjectId.TryParse(dto.DistrictId, out _)
                    && await _districtCollection.Find(x => x.DistrictId == dto.DistrictId).AnyAsync();

                if (!districtExists)
                    errors[nameof(IHouseFormDto.DistrictId)] = AppText.Get("Seçilen bölge bulunamadı.");
            }

            return errors;
        }

        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            await NormalizeAsync(createHouseDto);

            var value = _mapper.Map<House>(createHouseDto);
            value.ImageUrl = createHouseDto.Images.FirstOrDefault() ?? string.Empty;

            await _houseCollection.InsertOneAsync(value);
        }

        // ReplaceOne yerine sadece formdaki alanlar güncellenir; CreatedDate ve IsActive korunur
        public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            if (!ObjectId.TryParse(updateHouseDto.HouseId, out _))
                return;

            await NormalizeAsync(updateHouseDto);
            var dto = updateHouseDto;

            var update = Builders<House>.Update
                .Set(x => x.Title, dto.Title)
                .Set(x => x.TitleEn, dto.TitleEn)
                .Set(x => x.TitleDe, dto.TitleDe)
                .Set(x => x.Description, dto.Description)
                .Set(x => x.DescriptionEn, dto.DescriptionEn)
                .Set(x => x.DescriptionDe, dto.DescriptionDe)
                .Set(x => x.CategoryId, dto.CategoryId)
                .Set(x => x.DistrictId, dto.DistrictId)
                .Set(x => x.Address, dto.Address)
                .Set(x => x.PricePerNight, dto.PricePerNight)
                .Set(x => x.GuestCapacity, dto.GuestCapacity)
                .Set(x => x.BedroomCount, dto.BedroomCount)
                .Set(x => x.BedCount, dto.BedCount)
                .Set(x => x.BathroomCount, dto.BathroomCount)
                .Set(x => x.SquareMeters, dto.SquareMeters)
                .Set(x => x.Images, dto.Images)
                .Set(x => x.ImageUrl, dto.Images.FirstOrDefault() ?? string.Empty)
                .Set(x => x.AmenityIds, dto.AmenityIds)
                .Set(x => x.IsPublished, dto.IsPublished)
                .Set(x => x.IsFeatured, dto.IsFeatured);

            await _houseCollection.UpdateOneAsync(x => x.HouseId == dto.HouseId, update);
        }

        public async Task DeleteHouseAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return;

            await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
        }

        public async Task TogglePublishedAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return;

            var current = await _houseCollection.Find(x => x.HouseId == id).Project(x => (bool?)x.IsPublished).FirstOrDefaultAsync();
            if (current is null)
                return;

            await _houseCollection.UpdateOneAsync(x => x.HouseId == id, Builders<House>.Update.Set(x => x.IsPublished, !current.Value));
        }

        public async Task ToggleFeaturedAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return;

            var current = await _houseCollection.Find(x => x.HouseId == id).Project(x => (bool?)x.IsFeatured).FirstOrDefaultAsync();
            if (current is null)
                return;

            await _houseCollection.UpdateOneAsync(x => x.HouseId == id, Builders<House>.Update.Set(x => x.IsFeatured, !current.Value));
        }

        // Formdan gelen listeleri temizler: boş/tekrarlı görseller atılır, var olmayan olanak Id'leri ayıklanır
        private async Task NormalizeAsync(IHouseFormDto dto)
        {
            dto.Images = (dto.Images ?? new())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct()
                .Take(HouseFormRules.MaxImages)
                .ToList();

            var requestedIds = ValidIds(dto.AmenityIds ?? new());
            var existingIds = await _amenityCollection
                .Find(x => requestedIds.Contains(x.AmenityId))
                .Project(x => x.AmenityId)
                .ToListAsync();

            dto.AmenityIds = requestedIds.Where(existingIds.Contains).ToList();
        }

        private static DateTime AsDate(DateTime value) => DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);

        private static List<string> ValidIds(IEnumerable<string?> ids) =>
            ids.Where(x => ObjectId.TryParse(x, out _)).Select(x => x!).Distinct().ToList();
    }
}
