using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Dtos.AppUserDtos
{
    public class ResultAppUserDto
    {
        public string AppUserId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Country { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsActive { get; set; }

        public int ReservationCount { get; set; }

        public int CompletedStayCount { get; set; }

        public decimal TotalSpend { get; set; }

        public DateTime? LastStayDate { get; set; }

        public CustomerSegment Segment => CustomerSegmentRules.Of(ReservationCount, CompletedStayCount, TotalSpend);
    }
}
