using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Localization
{
    public static class CustomerLabels
    {
        // Gizlilik: "Ayşe Yılmaz" → "Ayşe Y."; ad bulunamazsa null (view çevrili "Misafir" yazar)
        public static string? ShortName(string? fullName)
        {
            var parts = (fullName ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return parts.Length switch
            {
                0 => null,
                1 => parts[0],
                _ => $"{parts[0]} {parts[^1][0]}."
            };
        }

        public static string Segment(CustomerSegment segment) => segment switch
        {
            CustomerSegment.Vip => "VIP",
            CustomerSegment.Regular => AppText.Get("Düzenli"),
            _ => AppText.Get("Yeni")
        };

        public static string SegmentBadge(CustomerSegment segment) => segment switch
        {
            CustomerSegment.Vip => "b-wait",
            CustomerSegment.Regular => "b-ok",
            _ => "b-done"
        };
    }
}
