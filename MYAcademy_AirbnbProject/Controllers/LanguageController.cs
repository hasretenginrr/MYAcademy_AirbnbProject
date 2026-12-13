using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class LanguageController : Controller
    {
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetLanguage(string culture, string? returnUrl)
        {
            // Listede olmayan bir değer gelirse (elle değiştirilmiş form vb.) varsayılana düş
            if (!AppCultures.IsSupported(culture))
                culture = AppCultures.Default;

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    HttpOnly = true,
                    SameSite = SameSiteMode.Lax
                });

            // Sadece kendi sitemizin adreslerine dön (open redirect açığına karşı)
            if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
                returnUrl = "/";

            return LocalRedirect(returnUrl);
        }
    }
}
