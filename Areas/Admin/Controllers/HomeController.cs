using BookSwap.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookSwap.Areas.Admin.Controllers
{
    public class HomeController : AdminBaseController
    {
        private readonly IStatisticsService _statisticsService;

        public HomeController(IStatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _statisticsService.GetDashboardAsync();
            return View(model);
        }
    }
}