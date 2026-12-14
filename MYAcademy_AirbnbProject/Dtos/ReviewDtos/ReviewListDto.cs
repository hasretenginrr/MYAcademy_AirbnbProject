namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ReviewListDto
    {
        public List<ResultReviewDto> Reviews { get; set; } = new();

        public ReviewStatisticsDto Statistics { get; set; } = new();
    }
}
