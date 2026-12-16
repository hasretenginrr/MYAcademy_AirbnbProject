using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Dtos.AiDtos
{
    public class ReviewAnalysisDto
    {
        public const int MaxReviews = 80;
        public const int MinReviews = 3;
        public const int MaxCommentLength = 500;
        public const int MaxThemes = 4;

        public ReviewSentiment Sentiment { get; set; }

        public string Summary { get; set; } = "";

        public List<string> Strengths { get; set; } = new();

        public List<string> Weaknesses { get; set; } = new();

        public string Suggestion { get; set; } = "";

        public int AnalyzedCount { get; set; }

        public double AverageRating { get; set; }

        public DateTime AnalyzedAt { get; set; }
    }
}
