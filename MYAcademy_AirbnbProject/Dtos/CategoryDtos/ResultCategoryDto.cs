using MYAcademy_AirbnbProject.Localization;

namespace MYAcademy_AirbnbProject.Dtos.CategoryDtos
{
    public class ResultCategoryDto
    {
        public string CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string? CategoryNameEn { get; set; }

        public string? CategoryNameDe { get; set; }

        public string? Description { get; set; }

        public string? DescriptionEn { get; set; }

        public string? DescriptionDe { get; set; }

        public string? Icon { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsActive { get; set; }

        // Seçili dile göre gösterilecek değer (fallback: Türkçe). Karar LocalizedText.Pick içinde.
        public string DisplayName => LocalizedText.Pick(CategoryName, CategoryNameEn, CategoryNameDe);
        public string DisplayDescription => LocalizedText.Pick(Description, DescriptionEn, DescriptionDe);
    }
}
