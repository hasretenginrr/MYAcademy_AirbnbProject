using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    // Hem düzenleme formunun modeli hem de formdan gelen veri. CreatedDate bilerek yok (güncellemede korunur).
    public class UpdateHouseDto : IHouseFormDto, IValidatableObject
    {
        [Required]
        public string HouseId { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(100, ErrorMessage = "Başlık en fazla {1} karakter olabilir.")]
        public string Title { get; set; }

        [StringLength(100, ErrorMessage = "İngilizce başlık en fazla {1} karakter olabilir.")]
        public string? TitleEn { get; set; }

        [StringLength(100, ErrorMessage = "Almanca başlık en fazla {1} karakter olabilir.")]
        public string? TitleDe { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(2000, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
        public string Description { get; set; }

        [StringLength(2000, ErrorMessage = "İngilizce açıklama en fazla {1} karakter olabilir.")]
        public string? DescriptionEn { get; set; }

        [StringLength(2000, ErrorMessage = "Almanca açıklama en fazla {1} karakter olabilir.")]
        public string? DescriptionDe { get; set; }

        [Required(ErrorMessage = "Kategori seçin.")]
        public string CategoryId { get; set; }

        [Required(ErrorMessage = "Bölge seçin.")]
        public string DistrictId { get; set; }

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(200, ErrorMessage = "Adres en fazla {1} karakter olabilir.")]
        public string Address { get; set; }

        // Tam sayı Euro: <input type="number"> noktalı gönderir, tr/de kültüründe nokta binlik ayırıcıdır
        [Range(typeof(decimal), "1", "1000000", ErrorMessage = "Gecelik fiyat {1} ile {2} arasında olmalıdır.")]
        public decimal PricePerNight { get; set; }

        [Range(1, 30, ErrorMessage = "Kapasite {1} ile {2} kişi arasında olmalıdır.")]
        public int GuestCapacity { get; set; }

        [Range(0, 20, ErrorMessage = "Yatak odası sayısı {1} ile {2} arasında olmalıdır.")]
        public int BedroomCount { get; set; }

        [Range(1, 50, ErrorMessage = "Yatak sayısı {1} ile {2} arasında olmalıdır.")]
        public int BedCount { get; set; }

        [Range(0, 20, ErrorMessage = "Banyo sayısı {1} ile {2} arasında olmalıdır.")]
        public int BathroomCount { get; set; }

        [Range(10, 5000, ErrorMessage = "Alan {1} ile {2} m² arasında olmalıdır.")]
        public int SquareMeters { get; set; }

        // İlk görsel kapak görselidir (servis ImageUrl'ü buna göre ayarlar)
        public List<string> Images { get; set; } = new();

        public List<string> AmenityIds { get; set; } = new();

        public bool IsPublished { get; set; }

        public bool IsFeatured { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
            HouseFormRules.ValidateImages(this);
    }
}
