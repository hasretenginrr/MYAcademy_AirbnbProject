using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class AppUserController : Controller
    {
        private readonly IAppUserService _appUserService;

        public AppUserController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public async Task<IActionResult> AppUserList()
        {
            var values = await _appUserService.GetAllAppUsersAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateAppUser()
        {
            return View(new CreateAppUserDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAppUser(CreateAppUserDto createAppUserDto)
        {
            if (!ModelState.IsValid)
                return View(createAppUserDto);

            await _appUserService.CreateAppUserAsync(createAppUserDto);
            return RedirectToAction(nameof(AppUserList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAppUser(string id)
        {
            var value = await _appUserService.GetByIdAppUserAsync(id);
            return value is null ? NotFound() : View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAppUser(UpdateAppUserDto updateAppUserDto)
        {
            if (!ModelState.IsValid)
                return View(updateAppUserDto);

            await _appUserService.UpdateAppUserAsync(updateAppUserDto);
            return RedirectToAction(nameof(AppUserList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAppUser(string id)
        {
            await _appUserService.DeleteAppUserAsync(id);
            return RedirectToAction(nameof(AppUserList));
        }
    }
}
