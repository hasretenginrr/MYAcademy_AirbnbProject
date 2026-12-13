namespace MYAcademy_AirbnbProject.Settings
{
    // Desteklenen diller tek yerde: Program.cs, LanguageController ve dil değiştirici buradan okur.
    public static class AppCultures
    {
        public const string Turkish = "tr-TR";
        public const string English = "en-US";
        public const string German = "de-DE";

        public const string Default = Turkish;

       
        public static readonly IReadOnlyList<(string Code, string NativeName, string ShortName)> All =
        [
            (Turkish, "Türkçe", "TR"),
            (English, "English", "EN"),
            (German, "Deutsch", "DE")
        ];

        public static bool IsSupported(string? culture) =>
            All.Any(x => string.Equals(x.Code, culture, StringComparison.OrdinalIgnoreCase));
    }
}
