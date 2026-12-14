namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ReviewStatisticsDto
    {
        public const int PositiveMinRating = 4;
        public const int TopHouseMinReviews = 2;

        public int TotalCount { get; set; }

        public int ApprovedCount { get; set; }

        public int PendingCount { get; set; }

        public int HiddenCount { get; set; }

        public int Last30DaysCount { get; set; }

        public double AverageRating { get; set; }

        public int PositivePercent { get; set; }

        public List<RatingCount> RatingDistribution { get; set; } = new();

        public List<TopRatedHouse> TopHouses { get; set; } = new();
    }

    public record RatingCount(int Rating, int Count);

    public record TopRatedHouse(string HouseId, string? Title, string? District, double AverageRating, int ReviewCount);
}
