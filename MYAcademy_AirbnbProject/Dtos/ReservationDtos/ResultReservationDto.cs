using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class ResultReservationDto
    {
        public string ReservationId { get; set; }

        public string HouseId { get; set; }

        public string AppUserId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public decimal NightlyPrice { get; set; }

        public int GuestCount { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime CreatedDate { get; set; }

        public ReservationStatus Status { get; set; }

        public PaymentStatus PaymentStatus { get; set; }

        // Gece sayısı ayrı alanda saklanmaz; tarihlerden türetilir
        public int Nights => (CheckOutDate.Date - CheckInDate.Date).Days;

        public string? HouseDisplayTitle { get; set; }

        public string? CustomerFullName { get; set; }
    }
}
