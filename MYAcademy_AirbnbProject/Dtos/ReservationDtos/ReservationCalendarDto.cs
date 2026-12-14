using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class ReservationCalendarDto
    {
        public const int DayCount = 7;

        public DateTime StartDate { get; set; }

        public List<DateTime> Days { get; set; } = new();

        public List<CalendarHouseRow> Rows { get; set; } = new();

        public List<int> OccupancyPercents { get; set; } = new();

        public DateTime PreviousStart => StartDate.AddDays(-DayCount);

        public DateTime NextStart => StartDate.AddDays(DayCount);
    }

    public class CalendarHouseRow
    {
        public string HouseId { get; set; }

        public string Title { get; set; }

        public bool IsPublished { get; set; }

        public List<CalendarSegment> Segments { get; set; } = new();
    }

    public record CalendarSegment(
        int Span,
        string? ReservationId = null,
        string? CustomerFullName = null,
        ReservationStatus? Status = null,
        int GuestCount = 0,
        DateTime? CheckInDate = null,
        DateTime? CheckOutDate = null,
        bool ContinuesBefore = false,
        bool ContinuesAfter = false)
    {
        public bool IsEmpty => ReservationId is null;
    }
}
