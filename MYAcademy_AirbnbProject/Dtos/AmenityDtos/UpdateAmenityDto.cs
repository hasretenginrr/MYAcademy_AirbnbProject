using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    // Hem güncelleme formunun modeli hem de formdan gelen veri olarak kullanılır.
    public class UpdateAmenityDto
    {
        [Required]
        public string AmenityId { get; set; }

        [Required(ErrorMessage = "Olanak adı zorunludur.")]
        [StringLength(60, ErrorMessage = "Olanak adı en fazla 60 karakter olabilir.")]
        public string AmenityName { get; set; }

        [StringLength(60, ErrorMessage = "İngilizce ad en fazla 60 karakter olabilir.")]
        public string? AmenityNameEn { get; set; }

        [StringLength(60, ErrorMessage = "Almanca ad en fazla 60 karakter olabilir.")]
        public string? AmenityNameDe { get; set; }

        [StringLength(10, ErrorMessage = "Simge en fazla 10 karakter olabilir.")]
        public string? Icon { get; set; }

        public bool IsActive { get; set; }
    }
}
