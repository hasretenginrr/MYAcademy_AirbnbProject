using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Enums;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        public const string ErrorMessageKey = "ReviewError";

        private readonly IReviewService _reviewService;
        private readonly IAiService _aiService;

        public ReviewController(IReviewService reviewService, IAiService aiService)
        {
            _reviewService = reviewService;
            _aiService = aiService;
        }

        public async Task<IActionResult> ReviewList()
        {
            var value = new ReviewListDto
            {
                Reviews = await _reviewService.GetAllReviewsAsync(),
                Statistics = await _reviewService.GetStatisticsAsync()
            };
            return View(value);
        }

        [HttpGet]
        public IActionResult CreateReview()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction(nameof(ReviewList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(string id, ReviewStatus status)
        {
            TempData[ErrorMessageKey] = await _reviewService.ChangeStatusAsync(id, status);
            return RedirectToAction(nameof(ReviewList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnalyzeReviews(CancellationToken cancellationToken)
        {
            var result = await _aiService.AnalyzeReviewsAsync(cancellationToken);
            return PartialView("_ReviewAnalysis", result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(string id)
        {
            await _reviewService.DeleteReviewAsync(id);
            return RedirectToAction(nameof(ReviewList));
        }
    }
}
