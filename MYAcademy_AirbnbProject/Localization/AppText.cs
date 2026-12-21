using Microsoft.Extensions.Localization;

namespace MYAcademy_AirbnbProject.Localization
{
    // View dışındaki kodun (statik etiket sınıfları, servis hata mesajları) çeviri noktası.
    // Admin metinlerinde anahtar Türkçe metnin kendisidir: çevirisi yoksa Türkçe döner, bu yüzden
    // SharedResource.tr.resx'e ayrıca eklemek gerekmez; en/de dosyalarına karşılığı yazılır.
    // Çeviri her çağrıda o isteğin seçili diline (CurrentUICulture) göre yapılır.
    public static class AppText
    {
        private static IStringLocalizer? _localizer;

        // Program.cs'te uygulama açılırken bir kez çağrılır
        public static void Initialize(IStringLocalizerFactory factory) =>
            _localizer = factory.Create(typeof(SharedResource));

        public static string Get(string text, params object[] args)
        {
            if (_localizer is null)
                return args.Length > 0 ? string.Format(text, args) : text;

            return args.Length > 0 ? _localizer[text, args].Value : _localizer[text].Value;
        }
    }
}
