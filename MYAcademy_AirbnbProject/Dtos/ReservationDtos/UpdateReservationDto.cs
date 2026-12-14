using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
   
    public class UpdateReservationDto
    {
        [Required]
        public string ReservationId { get; set; }

        [Required(ErrorMessage = "Giriş tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime? CheckInDate { get; set; }

        [Required(ErrorMessage = "Çıkış tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime? CheckOutDate { get; set; }

        [Required(ErrorMessage = "Misafir sayısı zorunludur.")]
        [Range(1, 50, ErrorMessage = "Misafir sayısı {1} ile {2} arasında olmalıdır.")]
        public int? GuestCount { get; set; }
    }
}
