using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Enums;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class ReservationController : Controller
    {
        public const string ErrorMessageKey = "ReservationError";
        public const string DetailViewDataKey = nameof(ResultReservationDto);

        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public async Task<IActionResult> ReservationList()
        {
            var values = await _reservationService.GetAllReservationsAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> Calendar(DateTime? start)
        {
            var value = await _reservationService.GetWeeklyCalendarAsync(start);
            return View(value);
        }

        [HttpGet]
        public async Task<IActionResult> CreateReservation()
        {
            await LoadFormOptionsAsync();
            return View(new CreateReservationDto { GuestCount = 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            if (ModelState.IsValid)
                AddErrors(await _reservationService.CreateReservationAsync(createReservationDto));

            if (!ModelState.IsValid)
            {
                await LoadFormOptionsAsync();
                return View(createReservationDto);
            }

            return RedirectToAction(nameof(ReservationList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReservation(string id)
        {
            var value = await _reservationService.GetByIdReservationAsync(id);
            if (value is null)
                return NotFound();

            await LoadDetailAsync(id);
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReservation(UpdateReservationDto updateReservationDto)
        {
            if (ModelState.IsValid)
                AddErrors(await _reservationService.UpdateReservationAsync(updateReservationDto));

            if (!ModelState.IsValid)
            {
                await LoadDetailAsync(updateReservationDto.ReservationId);
                return View(updateReservationDto);
            }

            return RedirectToAction(nameof(ReservationList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(string id, ReservationStatus status)
        {
            TempData[ErrorMessageKey] = await _reservationService.ChangeStatusAsync(id, status);
            return RedirectToAction(nameof(ReservationList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePaymentStatus(string id, PaymentStatus paymentStatus)
        {
            TempData[ErrorMessageKey] = await _reservationService.ChangePaymentStatusAsync(id, paymentStatus);
            return RedirectToAction(nameof(ReservationList));
        }

        private async Task LoadFormOptionsAsync()
        {
            ViewData[ReservationFormOptionsDto.ViewDataKey] = await _reservationService.GetFormOptionsAsync();
        }

        private async Task LoadDetailAsync(string id)
        {
            ViewData[DetailViewDataKey] = await _reservationService.GetReservationDetailAsync(id);
        }

        private void AddErrors(Dictionary<string, string> errors)
        {
            foreach (var error in errors)
                ModelState.AddModelError(error.Key, error.Value);
        }
    }
}
