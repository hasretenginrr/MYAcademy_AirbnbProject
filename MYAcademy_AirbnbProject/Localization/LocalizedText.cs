using System.Globalization;

namespace MYAcademy_AirbnbProject.Localization
{
    // Veritabanından gelen çok dilli içerikte "hangi alan gösterilecek?" kararı SADECE burada verilir.
    // View'lar bu kararı vermez; Result DTO'lardaki DisplayName/DisplayDescription gibi özellikler buraya sorar.
    public static class LocalizedText
    {
        // Seçili dildeki değer doluysa onu, boşsa Türkçeyi döndürür (fallback).
        public static string Pick(string? tr, string? en, string? de)
        {
            var selected = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
            {
                "en" => en,
                "de" => de,
                _ => tr
            };

            return string.IsNullOrWhiteSpace(selected) ? tr ?? string.Empty : selected;
        }

        // Admin listelerinde ana adın altında gösterilen "diğer dillerdeki" değerler (boşlar ve tekrarlar hariç)
        public static string Others(string? tr, string? en, string? de)
        {
            var shown = Pick(tr, en, de);

            return string.Join(" · ", new[] { tr, en, de }
                .Where(x => !string.IsNullOrWhiteSpace(x) && x != shown)
                .Distinct());
        }
    }
}
