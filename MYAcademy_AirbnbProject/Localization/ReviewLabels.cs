using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Localization
{
    public static class ReviewLabels
    {
        public static string Status(ReviewStatus status) => status switch
        {
            ReviewStatus.Pending => "Beklemede",
            ReviewStatus.Approved => "Yayında",
            ReviewStatus.Hidden => "Gizli",
            _ => status.ToString()
        };

        public static string StatusAction(ReviewStatus status) => status switch
        {
            ReviewStatus.Approved => "Onayla",
            ReviewStatus.Hidden => "Gizle",
            _ => status.ToString()
        };

        public static string StatusBadge(ReviewStatus status) => status switch
        {
            ReviewStatus.Approved => "b-ok",
            ReviewStatus.Pending => "b-wait",
            _ => "b-done"
        };
    }
}
