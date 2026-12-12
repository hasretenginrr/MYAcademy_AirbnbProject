using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class DistrictController : Controller
    {
        private readonly IDistrictService _districtService;

        public DistrictController(IDistrictService districtService)
        {
            _districtService = districtService;
        }

        public async Task<IActionResult> DistrictList()
        {
            var values = await _districtService.GetAllDistrictsAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateDistrict()
        {
            return View(new CreateDistrictDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDistrict(CreateDistrictDto createDistrictDto)
        {
            if (!ModelState.IsValid)
                return View(createDistrictDto);

            await _districtService.CreateDistrictAsync(createDistrictDto);
            return RedirectToAction(nameof(DistrictList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDistrict(string id)
        {
            var value = await _districtService.GetByIdDistrictAsync(id);
            return value is null ? NotFound() : View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDistrict(UpdateDistrictDto updateDistrictDto)
        {
            if (!ModelState.IsValid)
                return View(updateDistrictDto);

            await _districtService.UpdateDistrictAsync(updateDistrictDto);
            return RedirectToAction(nameof(DistrictList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDistrict(string id)
        {
            await _districtService.DeleteDistrictAsync(id);
            return RedirectToAction(nameof(DistrictList));
        }
    }
}
