using System.Security.Claims;
using BookSwap.Services;
using BookSwap.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookSwap.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;
        private readonly IBookService _bookService;

        public ReportsController(IReportService reportService, IBookService bookService)
        {
            _reportService = reportService;
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int bookId)
        {
            var book = await _bookService.GetByIdAsync(bookId);
            if (book == null)
            {
                return NotFound();
            }

            var model = new ReportFormViewModel
            {
                BookId = book.Id,
                BookTitle = book.Title
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReportFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            try
            {
                await _reportService.CreateAsync(model.BookId, userId, model.Reason);
                TempData["Success"] = "Thank you! The listing was reported and will be reviewed by an administrator.";
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Details", "Books", new { id = model.BookId });
        }
    }
}
