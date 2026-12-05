using BookSwap.Models;
using BookSwap.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BookSwap.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IBookService _bookService;

        public HomeController(ILogger<HomeController> logger, IBookService bookService)
        {
            _logger = logger;
            _bookService = bookService;
        }

        public async Task<IActionResult> Index()
        {
            var latestBooks = await _bookService.GetLatestAsync(3);
            return View(latestBooks);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Route("Home/StatusCode/{code:int}")]
        public IActionResult HttpStatusCodeHandler(int code)
        {
            if (code == 404)
            {
                return View("NotFound");
            }

            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
