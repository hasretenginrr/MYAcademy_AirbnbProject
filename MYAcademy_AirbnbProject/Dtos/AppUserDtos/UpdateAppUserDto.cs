using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AppUserDtos
{
    public class UpdateAppUserDto
    {
        [Required]
        public string AppUserId { get; set; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(35, ErrorMessage = "Ad en fazla {1} karakter olabilir.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(35, ErrorMessage = "Soyad en fazla {1} karakter olabilir.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(100, ErrorMessage = "E-posta en fazla {1} karakter olabilir.")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
        [StringLength(20, ErrorMessage = "Telefon en fazla {1} karakter olabilir.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Ülke zorunludur.")]
        [StringLength(50, ErrorMessage = "Ülke en fazla {1} karakter olabilir.")]
        public string Country { get; set; }

        public bool IsActive { get; set; }
    }
}
