using MYAcademy_AirbnbProject.Localization;

namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    public class ResultAmenityDto
    {
        public string AmenityId { get; set; }

        public string AmenityName { get; set; }

        public string? AmenityNameEn { get; set; }

        public string? AmenityNameDe { get; set; }

        public string? Icon { get; set; }

        public bool IsActive { get; set; }

        // Seçili dile göre gösterilecek değer (fallback: Türkçe). Karar LocalizedText.Pick içinde.
        public string DisplayName => LocalizedText.Pick(AmenityName, AmenityNameEn, AmenityNameDe);
    }
}
