using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AiDtos
{
    // Admin formundaki "Türkçeden çevir" isteği: formdaki Türkçe alanlar, sırasıyla
    public class TranslateRequestDto
    {
        public const int MaxTexts = 4;
        public const int MaxLength = 2000;

        [Required]
        public List<string> Texts { get; set; } = new();
    }

    public record TranslationItem(string En, string De);

    // Gemini'den beklenen JSON
    public class TranslationResponse
    {
        public List<TranslationResponseItem>? Translations { get; set; }
    }

    public class TranslationResponseItem
    {
        public string? En { get; set; }
        public string? De { get; set; }
    }
}
