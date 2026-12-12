using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Services.Abstract;
using System.Threading.Tasks;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public IActionResult CreateReview()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
           await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction("ReviewList");
        }

        public async Task<IActionResult> ReviewList()
        {
           var values= await _reviewService.GetAllReviewsAsync();
            return View(values);
        }

        public async Task<IActionResult> ReviewList2()
        {
            var values =await _reviewService.GetAllReviewsWithAppUsersAsync();
            return View(values);
        }

    }
}
