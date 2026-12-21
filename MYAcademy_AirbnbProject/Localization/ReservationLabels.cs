using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Localization
{
    public static class ReservationLabels
    {
        public static string Status(ReservationStatus status) => status switch
        {
            ReservationStatus.Pending => AppText.Get("Beklemede"),
            ReservationStatus.Confirmed => AppText.Get("Onaylandı"),
            ReservationStatus.Completed => AppText.Get("Tamamlandı"),
            ReservationStatus.Cancelled => AppText.Get("İptal edildi"),
            _ => status.ToString()
        };

        public static string StatusAction(ReservationStatus status) => status switch
        {
            ReservationStatus.Confirmed => AppText.Get("Onayla"),
            ReservationStatus.Completed => AppText.Get("Tamamla"),
            ReservationStatus.Cancelled => AppText.Get("İptal Et"),
            _ => status.ToString()
        };

        public static string StatusBadge(ReservationStatus status) => status switch
        {
            ReservationStatus.Pending => "b-wait",
            ReservationStatus.Confirmed => "b-ok",
            ReservationStatus.Completed => "b-done",
            ReservationStatus.Cancelled => "b-cancel",
            _ => "b-done"
        };

        public static string Payment(PaymentStatus status) => status switch
        {
            PaymentStatus.Unpaid => AppText.Get("Ödenmedi"),
            PaymentStatus.Paid => AppText.Get("Ödendi"),
            PaymentStatus.Refunded => AppText.Get("İade edildi"),
            _ => status.ToString()
        };

        public static string PaymentAction(PaymentStatus status) => status switch
        {
            PaymentStatus.Paid => AppText.Get("Ödendi İşaretle"),
            PaymentStatus.Refunded => AppText.Get("İade Et"),
            _ => status.ToString()
        };

        public static string Date(DateTime date) => date.ToString("dd.MM.yyyy");
    }
}
