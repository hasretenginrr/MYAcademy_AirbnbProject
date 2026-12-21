using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Localization
{
    public static class ReviewLabels
    {
        public static string Status(ReviewStatus status) => status switch
        {
            ReviewStatus.Pending => AppText.Get("Beklemede"),
            ReviewStatus.Approved => AppText.Get("Yayında"),
            ReviewStatus.Hidden => AppText.Get("Gizli"),
            _ => status.ToString()
        };

        public static string StatusAction(ReviewStatus status) => status switch
        {
            ReviewStatus.Approved => AppText.Get("Onayla"),
            ReviewStatus.Hidden => AppText.Get("Gizle"),
            _ => status.ToString()
        };

        public static string StatusBadge(ReviewStatus status) => status switch
        {
            ReviewStatus.Approved => "b-ok",
            ReviewStatus.Pending => "b-wait",
            _ => "b-done"
        };

        public static string Sentiment(ReviewSentiment sentiment) => sentiment switch
        {
            ReviewSentiment.Positive => AppText.Get("Genel olarak olumlu"),
            ReviewSentiment.Mixed => AppText.Get("Karışık"),
            ReviewSentiment.Negative => AppText.Get("Genel olarak olumsuz"),
            _ => sentiment.ToString()
        };

        public static string SentimentBadge(ReviewSentiment sentiment) => sentiment switch
        {
            ReviewSentiment.Positive => "b-ok",
            ReviewSentiment.Mixed => "b-wait",
            _ => "b-cancel"
        };
    }
}
