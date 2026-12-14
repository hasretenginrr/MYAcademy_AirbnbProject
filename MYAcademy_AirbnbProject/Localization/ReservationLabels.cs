using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Localization
{
    public static class ReservationLabels
    {
        public static string Status(ReservationStatus status) => status switch
        {
            ReservationStatus.Pending => "Beklemede",
            ReservationStatus.Confirmed => "Onaylandı",
            ReservationStatus.Completed => "Tamamlandı",
            ReservationStatus.Cancelled => "İptal edildi",
            _ => status.ToString()
        };

        public static string StatusAction(ReservationStatus status) => status switch
        {
            ReservationStatus.Confirmed => "Onayla",
            ReservationStatus.Completed => "Tamamla",
            ReservationStatus.Cancelled => "İptal Et",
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
            PaymentStatus.Unpaid => "Ödenmedi",
            PaymentStatus.Paid => "Ödendi",
            PaymentStatus.Refunded => "İade edildi",
            _ => status.ToString()
        };

        public static string PaymentAction(PaymentStatus status) => status switch
        {
            PaymentStatus.Paid => "Ödendi İşaretle",
            PaymentStatus.Refunded => "İade Et",
            _ => status.ToString()
        };

        public static string Date(DateTime date) => date.ToString("dd.MM.yyyy");
    }
}
