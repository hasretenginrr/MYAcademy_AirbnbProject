using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class CityController : Controller
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        public IActionResult CreateCity()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCity(CreateCityDto createCityDto)
        {
            await _cityService.CreateCityAsync(createCityDto);
            return RedirectToAction("Citylist");

        }

        public async Task<IActionResult> Citylist()
        {
            var values = await _cityService.GetAllCitiesAsync();
            return View(values);
        }

        public async Task<IActionResult> DeleteCity(string id)
        {
            await _cityService.DeleteCityAsync(id);
            return RedirectToAction("Citylist");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCity(string id)
        {
            var values = await _cityService.GetyByIdCityAsync(id);
            return View(values);
        }

        [HttpPost]

        public async Task<IActionResult> UpdateCity(UpdateCityDto updateCityDto)
        {
            await _cityService.UpdateCityAsync(updateCityDto);
            return RedirectToAction("Citylist");
        }
    }
}
