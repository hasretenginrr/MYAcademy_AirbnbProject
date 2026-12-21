using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
   
    public class StaysController : Controller
    {
        private readonly IStaysService _staysService;

        public StaysController(IStaysService staysService)
        {
            _staysService = staysService;
        }

        
        [HttpGet]
        public async Task<IActionResult> Index(HouseSearchFilterDto filter, string? q)
        {
            
            ModelState.Clear();

            var model = await _staysService.GetStaysPageAsync(filter, q);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(string id, DateTime? checkIn, DateTime? checkOut, int? guestCount)
        {
            var model = await _staysService.GetStayDetailAsync(id, checkIn, checkOut, guestCount);
            return model is null ? NotFound() : View(model);
        }
    }
}
