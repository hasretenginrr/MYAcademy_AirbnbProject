using System.Text.RegularExpressions;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public static class PersonalDataMasker
    {
        public const string EmailMask = "[e-posta]";
        public const string PhoneMask = "[telefon]";

        private static readonly TimeSpan MatchTimeout = TimeSpan.FromMilliseconds(200);

        private static readonly Regex EmailPattern =
            new(@"[\w.+-]+@[\w-]+(\.[\w-]+)+", RegexOptions.Compiled, MatchTimeout);

        private static readonly Regex PhonePattern =
            new(@"\+?\d[\d\s().-]{8,}\d", RegexOptions.Compiled, MatchTimeout);

        public static string Mask(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";

            var masked = EmailPattern.Replace(text, EmailMask);
            return PhonePattern.Replace(masked, PhoneMask);
        }
    }
}
