namespace MYAcademy_AirbnbProject.Enums
{
    public static class ReservationStatusRules
    {
        private static readonly Dictionary<ReservationStatus, ReservationStatus[]> Transitions = new()
        {
            [ReservationStatus.Pending] = new[] { ReservationStatus.Confirmed, ReservationStatus.Cancelled },
            [ReservationStatus.Confirmed] = new[] { ReservationStatus.Completed, ReservationStatus.Cancelled },
            [ReservationStatus.Completed] = Array.Empty<ReservationStatus>(),
            [ReservationStatus.Cancelled] = Array.Empty<ReservationStatus>()
        };

        public static IReadOnlyList<ReservationStatus> NextStatuses(ReservationStatus current) => Transitions[current];

        public static bool CanChange(ReservationStatus from, ReservationStatus to) => Transitions[from].Contains(to);

        public static bool IsEditable(ReservationStatus status) =>
            status is ReservationStatus.Pending or ReservationStatus.Confirmed;

        public static bool CanChangePayment(ReservationStatus status, PaymentStatus from, PaymentStatus to) =>
            (from, to) switch
            {
                (PaymentStatus.Unpaid, PaymentStatus.Paid) => status != ReservationStatus.Cancelled,
                (PaymentStatus.Paid, PaymentStatus.Refunded) => true,
                _ => false
            };
    }
}
