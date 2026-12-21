using MYAcademy_AirbnbProject.Dtos.HomeDtos;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.StaysDtos;
using MYAcademy_AirbnbProject.Enums;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    // Liste sayfası arama kuralını kendisi yazmaz (HouseService.SearchAsync); sadece ziyaretçi girdisini temizler.
    // Konaklama asistanı da filtreyi buraya verecek: AI'ın uydurduğu Id'ler de aynı temizlikten geçer.
    public class StaysService : IStaysService
    {
        private readonly IHouseService _houseService;
        private readonly IAiService _aiService;
        private readonly IReviewService _reviewService;
        private readonly IReservationService _reservationService;

        // Detay sayfasında gösterilecek en fazla dolu aralık sayısı
        private const int BookedRangeLimit = 6;

        public StaysService(IHouseService houseService, IAiService aiService, IReviewService reviewService,
            IReservationService reservationService)
        {
            _houseService = houseService;
            _aiService = aiService;
            _reviewService = reviewService;
            _reservationService = reservationService;
        }

        public async Task<StaysPageDto> GetStaysPageAsync(HouseSearchFilterDto filter, string? q = null)
        {
            string? explanation = null;
            string? error = null;

            if (!string.IsNullOrWhiteSpace(q))
            {
                var result = await _aiService.ParseStayRequestAsync(q);


                filter = result.Value?.Filter ?? new HouseSearchFilterDto();
                explanation = result.Value?.Explanation;
                error = result.ErrorMessage;
            }
            var options = await _houseService.GetFormOptionsAsync();

            // Ziyaretçi sadece aktif seçenekleri görür
            var districts = options.Districts.Where(x => x.IsActive).ToList();
            var categories = options.Categories.Where(x => x.IsActive).ToList();
            var amenities = options.Amenities.Where(x => x.IsActive).ToList();

            var notices = new List<StaysNotice>();
            var clean = Normalize(filter, districts, categories, amenities, notices);

            return new StaysPageDto
            {
                Filter = clean,
                Houses = await _houseService.SearchAsync(clean),
                Districts = districts,
                Categories = categories,
                Amenities = amenities,
                Notices = notices,
                AssistantQuery = q,
                AssistantError = error,
                AssistantExplanation = explanation
            };
        }

        public async Task<StayDetailDto?> GetStayDetailAsync(string id, DateTime? checkIn = null, DateTime? checkOut = null,
            int? guestCount = null)
        {
            var house = await _houseService.GetPublishedHouseAsync(id);

            if (house is null)
                return null;

            var options = await _houseService.GetFormOptionsAsync();
            var reviews = await _reviewService.GetApprovedReviewsByHouseAsync(house.HouseId);
            var similarHouses = new List<ResultHouseDto>();

            if (!string.IsNullOrWhiteSpace(house.CategoryId))
            {
                var found = await _houseService.SearchAsync(new HouseSearchFilterDto
                {
                    CategoryId = house.CategoryId
                });
                similarHouses = found.Where(x => x.HouseId != house.HouseId).Take(3).ToList();
            }

            return new StayDetailDto
            {
                House = house,
                Amenities = options.Amenities
                    .Where(x => x.IsActive && house.AmenityIds.Contains(x.Id))
                    .ToList(),
                Reviews = reviews.Select(HomeReviewDto.From).ToList(),
                SimilarHouses = similarHouses,
                Quote = await BuildQuoteAsync(house, checkIn, checkOut, guestCount)
            };
        }

        // Ücret kuralı rezervasyonla aynı: gece sayısı × güncel gecelik fiyat; müsaitlikte iptaller sayılmaz
        private async Task<StayQuoteDto> BuildQuoteAsync(ResultHouseDto house, DateTime? checkIn, DateTime? checkOut,
            int? guestCount)
        {
            var quote = new StayQuoteDto
            {
                CheckIn = checkIn?.Date,
                CheckOut = checkOut?.Date,
                GuestCount = guestCount is > 0 ? Math.Min(guestCount.Value, StaysPageDto.MaxGuests) : null,
                NightlyPrice = house.PricePerNight,
                BookedRanges = await _reservationService.GetUpcomingBookedRangesAsync(house.HouseId, BookedRangeLimit)
            };

            if (!checkIn.HasValue && !checkOut.HasValue)
                return quote;

            var notices = new List<StaysNotice>();
            var (start, end) = NormalizeDates(checkIn, checkOut, notices);

            if (notices.Count > 0)
            {
                quote.Status = notices[0] switch
                {
                    StaysNotice.OneDate => StayQuoteStatus.OneDate,
                    StaysNotice.PastDate => StayQuoteStatus.PastDate,
                    _ => StayQuoteStatus.InvalidDates
                };
                return quote;
            }

            quote.Nights = (end!.Value - start!.Value).Days;

            if (quote.GuestCount > house.GuestCapacity)
            {
                quote.Status = StayQuoteStatus.TooManyGuests;
                return quote;
            }

            quote.Status = await _reservationService.IsAvailableAsync(house.HouseId, start.Value, end.Value)
                ? StayQuoteStatus.Available
                : StayQuoteStatus.Unavailable;

            return quote;
        }

        private static HouseSearchFilterDto Normalize(HouseSearchFilterDto filter,
            List<HouseFormOption> districts, List<HouseFormOption> categories, List<HouseFormOption> amenities,
            List<StaysNotice> notices)
        {
            // Listede olmayan (silinmiş, pasif ya da elle yazılmış) Id'ler sessizce atılır
            var districtId = districts.Any(x => x.Id == filter.DistrictId) ? filter.DistrictId : null;
            var categoryId = categories.Any(x => x.Id == filter.CategoryId) ? filter.CategoryId : null;
            var amenityIds = (filter.AmenityIds ?? new())
                .Where(id => amenities.Any(x => x.Id == id))
                .Distinct()
                .ToList();

            int? guestCount = filter.GuestCount is > 0 ? Math.Min(filter.GuestCount.Value, StaysPageDto.MaxGuests) : null;

            decimal? minPrice = filter.MinPrice is > 0 ? filter.MinPrice : null;
            decimal? maxPrice = filter.MaxPrice is > 0 ? filter.MaxPrice : null;
            if (minPrice > maxPrice)
                (minPrice, maxPrice) = (maxPrice, minPrice);

            var (checkIn, checkOut) = NormalizeDates(filter.CheckIn, filter.CheckOut, notices);

            // Sadece listede sunulan puan eşikleri kabul edilir
            double? minRating = filter.MinRating is { } r && StaysPageDto.RatingOptions.Contains(r) ? r : null;

            return new HouseSearchFilterDto
            {
                DistrictId = districtId,
                CategoryId = categoryId,
                GuestCount = guestCount,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                AmenityIds = amenityIds,
                CheckIn = checkIn,
                CheckOut = checkOut,
                MinRating = minRating,
                Sort = Enum.IsDefined(filter.Sort) ? filter.Sort : HouseSortOption.Recommended
            };
        }

        // Tarih filtresi ya iki tarihle birlikte geçerli uygulanır ya da hiç uygulanmaz (uyarıyla)
        private static (DateTime? CheckIn, DateTime? CheckOut) NormalizeDates(DateTime? checkIn, DateTime? checkOut,
            List<StaysNotice> notices)
        {
            if (!checkIn.HasValue && !checkOut.HasValue)
                return (null, null);

            if (!checkIn.HasValue || !checkOut.HasValue)
            {
                notices.Add(StaysNotice.OneDate);
                return (null, null);
            }

            var start = checkIn.Value.Date;
            var end = checkOut.Value.Date;

            if (start < DateTime.Today)
            {
                notices.Add(StaysNotice.PastDate);
                return (null, null);
            }

            if (end <= start)
            {
                notices.Add(StaysNotice.InvalidDates);
                return (null, null);
            }

            return (start, end);
        }
    }
}
