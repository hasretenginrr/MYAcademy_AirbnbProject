using MYAcademy_AirbnbProject.Localization;

namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class ResultDistrictDto
    {
        public string DistrictId { get; set; }

        public string DistrictName { get; set; }

        public string? DistrictNameEn { get; set; }

        public string? DistrictNameDe { get; set; }

        public string? Description { get; set; }

        public string? DescriptionEn { get; set; }

        public string? DescriptionDe { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsActive { get; set; }

        public int HouseCount { get; set; }

        public decimal AveragePrice { get; set; }

        public int ReservationCount { get; set; }

        public decimal Revenue { get; set; }

        // Seçili dile göre gösterilecek değer (fallback: Türkçe). Karar LocalizedText.Pick içinde.
        public string DisplayName => LocalizedText.Pick(DistrictName, DistrictNameEn, DistrictNameDe);
        public string DisplayDescription => LocalizedText.Pick(Description, DescriptionEn, DescriptionDe);
    }
}
