using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    // Hem güncelleme formunun modeli hem de formdan gelen veri olarak kullanılır.
    public class UpdateDistrictDto
    {
        [Required]
        public string DistrictId { get; set; }

        [Required(ErrorMessage = "Bölge adı zorunludur.")]
        [StringLength(60, ErrorMessage = "Bölge adı en fazla 60 karakter olabilir.")]
        public string DistrictName { get; set; }

        [StringLength(60, ErrorMessage = "İngilizce ad en fazla 60 karakter olabilir.")]
        public string? DistrictNameEn { get; set; }

        [StringLength(60, ErrorMessage = "Almanca ad en fazla 60 karakter olabilir.")]
        public string? DistrictNameDe { get; set; }

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string? Description { get; set; }

        [StringLength(500, ErrorMessage = "İngilizce açıklama en fazla 500 karakter olabilir.")]
        public string? DescriptionEn { get; set; }

        [StringLength(500, ErrorMessage = "Almanca açıklama en fazla 500 karakter olabilir.")]
        public string? DescriptionDe { get; set; }

        [Url(ErrorMessage = "Geçerli bir görsel adresi girin (http/https).")]
        [StringLength(500, ErrorMessage = "Görsel adresi en fazla 500 karakter olabilir.")]
        public string? ImageUrl { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsActive { get; set; }
    }
}
