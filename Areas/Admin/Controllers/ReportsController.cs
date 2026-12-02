using BookSwap.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookSwap.Areas.Admin.Controllers
{
    public class ReportsController : AdminBaseController
    {
        private readonly IReportService _reportService;
        private readonly IBookService _bookService;

        public ReportsController(IReportService reportService, IBookService bookService)
        {
            _reportService = reportService;
            _bookService = bookService;
        }

        public async Task<IActionResult> Index(bool showAll = false)
        {
            var reports = await _reportService.GetAllAsync(onlyUnresolved: !showAll);
            ViewBag.ShowAll = showAll;
            return View(reports);
        }

        [HttpPost]
        public async Task<IActionResult> Dismiss(int id)
        {
            try
            {
                await _reportService.ResolveAsync(id);
                TempData["Success"] = "The report was dismissed.";
            }
            catch (ArgumentException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteListing(int bookId)
        {
            var book = await _bookService.GetByIdAsync(bookId);
            if (book == null)
            {
                return NotFound();
            }

            await _bookService.DeleteAsync(bookId);
            TempData["Success"] = $"The listing \"{book.Title}\" was deleted.";

            return RedirectToAction(nameof(Index));
        }
    }
}