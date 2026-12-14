using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewStatisticsComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke(ReviewStatisticsDto statistics)
        {
            return View(statistics);
        }
    }
}
