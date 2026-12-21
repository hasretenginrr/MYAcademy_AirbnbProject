using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.AiDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    // Admin formlarındaki "Türkçeden çevir (AI)" butonu buraya JSON ile istek atar.
    // Sonuç sadece formu doldurur; kayıt, admin formu gönderdiğinde yapılır.
    [Authorize]
    public class TranslationController : Controller
    {
        private readonly IAiService _aiService;

        public TranslationController(IAiService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Translate([FromBody] TranslateRequestDto request, CancellationToken cancellationToken)
        {
            var result = await _aiService.TranslateAsync(request?.Texts ?? new(), cancellationToken);

            return Json(new
            {
                success = result.Success,
                items = result.Value,
                error = result.ErrorMessage
            });
        }
    }
}
