using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class HouseController : Controller
    {
        private readonly IHouseService _houseService;

        public HouseController(IHouseService houseService)
        {
            _houseService = houseService;
        }

        public async Task<IActionResult> HouseList()
        {
            var values = await _houseService.GetAllHousesAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateHouse()
        {
            await LoadFormOptionsAsync();
            return View(new CreateHouseDto { IsPublished = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            await AddReferenceErrorsAsync(createHouseDto);

            if (!ModelState.IsValid)
            {
                await LoadFormOptionsAsync();
                return View(createHouseDto);
            }

            await _houseService.CreateHouseAsync(createHouseDto);
            return RedirectToAction(nameof(HouseList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHouse(string id)
        {
            var value = await _houseService.GetByIdHouseAsync(id);
            if (value is null)
                return NotFound();

            await LoadFormOptionsAsync();
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
        {
            await AddReferenceErrorsAsync(updateHouseDto);

            if (!ModelState.IsValid)
            {
                await LoadFormOptionsAsync();
                return View(updateHouseDto);
            }

            await _houseService.UpdateHouseAsync(updateHouseDto);
            return RedirectToAction(nameof(HouseList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHouse(string id)
        {
            await _houseService.DeleteHouseAsync(id);
            return RedirectToAction(nameof(HouseList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePublished(string id)
        {
            await _houseService.TogglePublishedAsync(id);
            return RedirectToAction(nameof(HouseList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFeatured(string id)
        {
            await _houseService.ToggleFeaturedAsync(id);
            return RedirectToAction(nameof(HouseList));
        }

        private async Task LoadFormOptionsAsync()
        {
            ViewData[HouseFormOptionsDto.ViewDataKey] = await _houseService.GetFormOptionsAsync();
        }

        private async Task AddReferenceErrorsAsync(IHouseFormDto dto)
        {
            foreach (var error in await _houseService.ValidateReferencesAsync(dto))
                ModelState.AddModelError(error.Key, error.Value);
        }
    }
}
