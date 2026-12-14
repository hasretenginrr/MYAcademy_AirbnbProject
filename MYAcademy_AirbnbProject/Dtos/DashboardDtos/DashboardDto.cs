using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Dtos.DashboardDtos
{
    public class DashboardDto
    {
        public const int RevenueMonths = 6;
        public const int OccupancyDaysBefore = 13;
        public const int OccupancyDaysAfter = 14;
        public const int UpcomingDays = 7;

        public decimal TotalRevenue { get; set; }

        public decimal ThisMonthRevenue { get; set; }

        public decimal LastMonthRevenue { get; set; }

        public int? RevenueChangePercent => LastMonthRevenue == 0
            ? null
            : (int)Math.Round((ThisMonthRevenue - LastMonthRevenue) / LastMonthRevenue * 100);

        public int TodayOccupancyPercent { get; set; }

        public int ActiveReservationCount { get; set; }

        public int PendingReservationCount { get; set; }

        public decimal AverageReservationAmount { get; set; }

        public int PublishedHouseCount { get; set; }

        public int CustomerCount { get; set; }

        public int VipCustomerCount { get; set; }

        public double AverageRating { get; set; }

        public int PendingReviewCount { get; set; }

        public List<ChartPoint> MonthlyRevenue { get; set; } = new();

        public List<ChartPoint> DailyOccupancy { get; set; } = new();

        public List<UpcomingCheckIn> UpcomingCheckIns { get; set; } = new();
    }

    public record ChartPoint(string Label, decimal Value, bool IsCurrent);

    public record UpcomingCheckIn(
        string ReservationId,
        DateTime CheckInDate,
        DateTime CheckOutDate,
        string? HouseTitle,
        string? CustomerFullName,
        int GuestCount,
        ReservationStatus Status);
}
