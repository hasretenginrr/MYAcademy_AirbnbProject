using System.Text.RegularExpressions;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public static class PersonalDataMasker
    {
        public const string EmailMask = "[e-posta]";
        public const string PhoneMask = "[telefon]";

        private const int MinPhoneDigits = 10;

        private static readonly TimeSpan MatchTimeout = TimeSpan.FromMilliseconds(200);

        private static readonly Regex EmailPattern =
            new(@"[\w.+-]+@[\w-]+(\.[\w-]+)+", RegexOptions.Compiled, MatchTimeout);

        private static readonly Regex PhonePattern =
            new(@"\+?\d[\d\s().-]{8,}\d", RegexOptions.Compiled, MatchTimeout);

        // 19.12.2026, 19-12-2026, 2026-12-19; yılsız 19.12 sadece "19.12 - 21.12.2026" gibi aralıklarda
        private static readonly Regex DatePattern =
            new(@"(?<![\d.])(?:(?:0?[1-9]|[12]\d|3[01])(?:[.-](?:0?[1-9]|1[0-2])[.-]20\d{2}|\.(?:0?[1-9]|1[0-2])(?=\s*-\s*\d{1,2}\.\d{1,2}\.20\d{2}))|20\d{2}-(?:0[1-9]|1[0-2])-(?:0[1-9]|[12]\d|3[01]))(?![\d.])",
                RegexOptions.Compiled, MatchTimeout);

        public static string Mask(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";

            var masked = EmailPattern.Replace(text, EmailMask);
            return PhonePattern.Replace(masked, match => IsPhone(match.Value) ? PhoneMask : match.Value);
        }

        // Tarih ve fiyat aralıkları da rakam + ayraçtan oluşur; tarihler çıkarılınca yeterli rakam kalıyorsa telefondur
        private static bool IsPhone(string candidate) =>
            DatePattern.Replace(candidate, "").Count(char.IsDigit) >= MinPhoneDigits;
    }
}
