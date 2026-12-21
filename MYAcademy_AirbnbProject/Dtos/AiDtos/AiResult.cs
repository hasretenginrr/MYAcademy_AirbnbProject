using MYAcademy_AirbnbProject.Localization;

namespace MYAcademy_AirbnbProject.Dtos.AiDtos
{
    public sealed record AiResult<T>(bool Success, T? Value, string? ErrorMessage)
    {
        public static AiResult<T> Ok(T value) => new(true, value, null);

        // Mesaj isteğin seçili diline çevrilir (AiErrors sabitleri Türkçe anahtardır)
        public static AiResult<T> Fail(string message) => new(false, default, AppText.Get(message));
    }

    public static class AiErrors
    {
        public const string NotConfigured = "AI özelliği yapılandırılmamış (Gemini API anahtarı bulunamadı).";
        public const string Misconfigured = "AI ayarları geçersiz (API anahtarı veya model adı). Uygulama ayarlarını kontrol edin.";
        public const string QuotaExceeded = "AI kullanım kotası şu an dolu. Birkaç dakika sonra tekrar deneyin.";
        public const string Timeout = "AI zamanında cevap vermedi. Lütfen tekrar deneyin.";
        public const string Unavailable = "AI servisine şu an ulaşılamıyor. Diğer işlemleriniz etkilenmez.";
        public const string InvalidResponse = "AI beklenmeyen bir cevap döndürdü. Lütfen tekrar deneyin.";
    }
}
