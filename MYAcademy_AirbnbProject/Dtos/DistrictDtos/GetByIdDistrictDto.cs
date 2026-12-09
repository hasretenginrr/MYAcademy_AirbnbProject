namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class GetByIdDistrictDto
    {
        public string DistrictId { get; set; }

        public string DistrictName { get; set; }

        public string CountryName { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public bool IsActive { get; set; } 
    }
}
