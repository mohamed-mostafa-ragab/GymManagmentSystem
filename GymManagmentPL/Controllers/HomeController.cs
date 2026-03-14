using GymManagmentBLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentPL.Controllers
{
    [Authorize]
    public class HomeController(IAnalyticsService analytics) : Controller
    {
        private readonly IAnalyticsService _analytics = analytics;

        public IActionResult Index()
        {
            var Data = _analytics.GetAnalyticsData();
            return View(Data);
        }
    }
}
