using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Localization
{
    public static class CustomerLabels
    {
        public static string Segment(CustomerSegment segment) => segment switch
        {
            CustomerSegment.Vip => "VIP",
            CustomerSegment.Regular => "Düzenli",
            _ => "Yeni"
        };

        public static string SegmentBadge(CustomerSegment segment) => segment switch
        {
            CustomerSegment.Vip => "b-wait",
            CustomerSegment.Regular => "b-ok",
            _ => "b-done"
        };
    }
}
