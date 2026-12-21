using Microsoft.AspNetCore.Http.Extensions;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Dtos.StaysDtos
{
    // Ziyaretçi liste sayfası: uygulanan filtre (düzeltilmiş hali), sonuçlar, form seçenekleri, uyarılar
    public class StaysPageDto
    {
        public const int MaxGuests = 20;

        // Puan filtresindeki seçenekler ("4,5 ve üzeri" gibi)
        public static readonly double[] RatingOptions = { 4.5, 4, 3.5, 3 };

        public HouseSearchFilterDto Filter { get; set; } = new();

        public List<ResultHouseDto> Houses { get; set; } = new();

        public List<HouseFormOption> Districts { get; set; } = new();

        public List<HouseFormOption> Categories { get; set; } = new();

        public List<HouseFormOption> Amenities { get; set; } = new();

        // Filtre düzeltilirken (ör. geçmiş tarih) kullanıcıya gösterilecek uyarılar
        public List<StaysNotice> Notices { get; set; } = new();

        public string? AssistantQuery { get; set; } 
        public string? AssistantExplanation { get; set; }
        public string? AssistantError { get; set; }


        // Tarih filtresi geçerliyse gece sayısı (kartta toplam tutar için); değilse 0
        public int Nights =>
            Filter.CheckIn.HasValue && Filter.CheckOut.HasValue
                ? Math.Max(0, (Filter.CheckOut.Value.Date - Filter.CheckIn.Value.Date).Days)
                : 0;

        public bool HasActiveFilters =>
            Filter.DistrictId is not null || Filter.CategoryId is not null || Filter.GuestCount.HasValue
            || Filter.MinPrice.HasValue || Filter.MaxPrice.HasValue || Filter.AmenityIds.Count > 0
            || Filter.CheckIn.HasValue || Filter.CheckOut.HasValue || Filter.MinRating.HasValue;

        // Mevcut filtreyi query string olarak verir; "except" ile bir filtre (veya bir olanak) çıkarılır.
        // Aktif filtre etiketlerindeki "kaldır" linkleri bunu kullanır.
        public string QueryString(StaysFilterField? except = null, string? exceptAmenityId = null)
        {
            var query = new QueryBuilder();

            if (Filter.DistrictId is not null && except != StaysFilterField.District)
                query.Add(nameof(HouseSearchFilterDto.DistrictId), Filter.DistrictId);

            if (Filter.CategoryId is not null && except != StaysFilterField.Category)
                query.Add(nameof(HouseSearchFilterDto.CategoryId), Filter.CategoryId);

            if (Filter.GuestCount.HasValue && except != StaysFilterField.Guests)
                query.Add(nameof(HouseSearchFilterDto.GuestCount), Filter.GuestCount.Value.ToString());

            if (except != StaysFilterField.Price)
            {
                if (Filter.MinPrice.HasValue)
                    query.Add(nameof(HouseSearchFilterDto.MinPrice), Filter.MinPrice.Value.ToString("0"));
                if (Filter.MaxPrice.HasValue)
                    query.Add(nameof(HouseSearchFilterDto.MaxPrice), Filter.MaxPrice.Value.ToString("0"));
            }

            foreach (var amenityId in Filter.AmenityIds.Where(x => x != exceptAmenityId))
                query.Add(nameof(HouseSearchFilterDto.AmenityIds), amenityId);

            if (except != StaysFilterField.Dates)
            {
                if (Filter.CheckIn.HasValue)
                    query.Add(nameof(HouseSearchFilterDto.CheckIn), Filter.CheckIn.Value.ToString("yyyy-MM-dd"));
                if (Filter.CheckOut.HasValue)
                    query.Add(nameof(HouseSearchFilterDto.CheckOut), Filter.CheckOut.Value.ToString("yyyy-MM-dd"));
            }

            if (Filter.MinRating.HasValue && except != StaysFilterField.Rating)
                query.Add(nameof(HouseSearchFilterDto.MinRating),
                    Filter.MinRating.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));

            if (Filter.Sort != HouseSortOption.Recommended)
                query.Add(nameof(HouseSearchFilterDto.Sort), Filter.Sort.ToString());

            return query.ToString();
        }
    }

    // Tarih/misafir verilirse detay linkine taşınır: detay sayfası ücreti doğrudan hesaplar
    public record StayCardDto(ResultHouseDto House, int Nights = 0, DateTime? CheckIn = null, DateTime? CheckOut = null,
        int? GuestCount = null)
    {
        public decimal TotalPrice => House.PricePerNight * Nights;
    }

    public enum StaysFilterField
    {
        District,
        Category,
        Guests,
        Price,
        Dates,
        Rating
    }

   
    public enum StaysNotice
    {
        PastDate,
        InvalidDates,
        OneDate
    }
}
