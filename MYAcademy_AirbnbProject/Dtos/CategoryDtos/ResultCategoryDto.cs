namespace MYAcademy_AirbnbProject.Dtos.CategoryDtos
{
    public class ResultCategoryDto
    {
        public string CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string? CategoryNameEn { get; set; }

        public string? Description { get; set; }

        public string? DescriptionEn { get; set; }

        public string? Icon { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsActive { get; set; }
    }
}
