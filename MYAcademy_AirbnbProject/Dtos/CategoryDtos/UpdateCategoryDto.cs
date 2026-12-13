using System.ComponentModel.DataAnnotations;
using MYAcademy_AirbnbProject.Validation;

namespace MYAcademy_AirbnbProject.Dtos.CategoryDtos
{
    // Hem güncelleme formunun modeli hem de formdan gelen veri olarak kullanılır.
    public class UpdateCategoryDto
    {
        [Required]
        public string CategoryId { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olabilir.")]
        public string CategoryName { get; set; }

        [StringLength(50, ErrorMessage = "İngilizce ad en fazla 50 karakter olabilir.")]
        public string? CategoryNameEn { get; set; }

        [StringLength(50, ErrorMessage = "Almanca ad en fazla 50 karakter olabilir.")]
        public string? CategoryNameDe { get; set; }

        [StringLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olabilir.")]
        public string? Description { get; set; }

        [StringLength(250, ErrorMessage = "İngilizce açıklama en fazla 250 karakter olabilir.")]
        public string? DescriptionEn { get; set; }

        [StringLength(250, ErrorMessage = "Almanca açıklama en fazla 250 karakter olabilir.")]
        public string? DescriptionDe { get; set; }

        [Required(ErrorMessage = "Lütfen bir ikon seçin.")]
        [CategoryIcon]
        public string Icon { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsActive { get; set; }
    }
}
