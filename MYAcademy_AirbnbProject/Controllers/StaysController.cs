using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    // Ziyaretçi tarafı: giriş gerektirmez
    public class StaysController : Controller
    {
        private readonly IStaysService _staysService;

        public StaysController(IStaysService staysService)
        {
            _staysService = staysService;
        }

        // GET: filtreler query string'den HouseSearchFilterDto'ya bağlanır (paylaşılabilir/yer imi eklenebilir URL)
        [HttpGet]
        public async Task<IActionResult> Index(HouseSearchFilterDto filter)
        {
            // Bağlanamayan değerler (ör. "abc" fiyat) hata sayfası yerine yok sayılır; servis filtreyi zaten temizliyor
            ModelState.Clear();

            var model = await _staysService.GetStaysPageAsync(filter);
            return View(model);
        }
    }
}
