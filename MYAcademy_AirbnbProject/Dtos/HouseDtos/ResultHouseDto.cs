using MYAcademy_AirbnbProject.Localization;

namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class ResultHouseDto
    {
        public string HouseId { get; set; }

        public string Title { get; set; }

        public string? TitleEn { get; set; }

        public string? TitleDe { get; set; }

        public string Description { get; set; }

        public string? DescriptionEn { get; set; }

        public string? DescriptionDe { get; set; }

        public string? DistrictId { get; set; }

        public string? CategoryId { get; set; }

        public string? Address { get; set; }

        public decimal PricePerNight { get; set; }

        public int GuestCapacity { get; set; }

        public int BedroomCount { get; set; }

        public int BedCount { get; set; }

        public int BathroomCount { get; set; }

        public int SquareMeters { get; set; }

        public string? ImageUrl { get; set; }

        public List<string> Images { get; set; } = new();

        public List<string> AmenityIds { get; set; } = new();

        public bool IsPublished { get; set; }

        public bool IsFeatured { get; set; }

        public DateTime CreatedDate { get; set; }

        // İlişkili kayıtların seçili dildeki adları (serviste doldurulur).
        // Referans silinmiş/geçersizse null kalır; view "bulunamadı" gösterir, hata oluşmaz.
        public string? CategoryDisplayName { get; set; }

        public string? DistrictDisplayName { get; set; }

        // Onaylı yorumların ortalaması (serviste aggregation ile); yorum yoksa null
        public double? AverageRating { get; set; }

        public int ReviewCount { get; set; }

        // Seçili dile göre gösterilecek değer (fallback: Türkçe). Karar LocalizedText.Pick içinde.
        public string DisplayTitle => LocalizedText.Pick(Title, TitleEn, TitleDe);
        public string DisplayDescription => LocalizedText.Pick(Description, DescriptionEn, DescriptionDe);
    }
}
