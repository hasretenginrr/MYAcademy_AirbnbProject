namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class ResultDistrictDto
    {
        public string DistrictId { get; set; }

        public string DistrictName { get; set; }

        public string? DistrictNameEn { get; set; }

        public string? Description { get; set; }

        public string? DescriptionEn { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsActive { get; set; }
    }
}
