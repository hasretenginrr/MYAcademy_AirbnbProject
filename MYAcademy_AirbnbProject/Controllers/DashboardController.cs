using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class DashboardController : Controller
    {
        [Authorize]

        public IActionResult Index()
        {
            return View();
        }
    }
}
