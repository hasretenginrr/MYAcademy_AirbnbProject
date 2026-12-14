using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ResultReviewDto
    {
        public string ReviewId { get; set; }

        public string HouseId { get; set; }

        public string AppUserId { get; set; }

        public string Comment { get; set; }

        public int Rating { get; set; }

        public DateTime CreatedDate { get; set; }

        public ReviewStatus Status { get; set; }

        public string? HouseDisplayTitle { get; set; }

        public string? CustomerFullName { get; set; }
    }
}
