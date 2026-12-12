using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class AmenityController : Controller
    {
        private readonly IAmenityService _amenityService;

        public AmenityController(IAmenityService amenityService)
        {
            _amenityService = amenityService;
        }

        public  async Task<IActionResult> AmenityList()
        {
           var values= await _amenityService.GetAllAmenitiesAsync();
            return View(values);
        }
        [HttpGet]

        public IActionResult CreateAmenity()
        {
            return View(new CreateAmenityDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> CreateAmenity(CreateAmenityDto createAmenityDto)
        { 
            if (!ModelState.IsValid)
                return View(createAmenityDto);

            await _amenityService.CreateAmenityAsync(createAmenityDto);
            return RedirectToAction(nameof(AmenityList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAmenity(string id)
        {
            var value = await _amenityService.GetByIdAmenityAsync(id);
            return value is null ? NotFound() : View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAmenity(UpdateAmenityDto updateAmenityDto)
        {
            if (!ModelState.IsValid)
                return View(updateAmenityDto);
            await _amenityService.UpdateAmenityAsync(updateAmenityDto);
            return RedirectToAction(nameof(AmenityList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAmenity(string id)
        {
            await _amenityService.DeleteAmenityAsync(id);
            return RedirectToAction(nameof(AmenityList));
        }
    }
}
