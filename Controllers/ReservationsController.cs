using System.Security.Claims;
using BookSwap.Services;
using BookSwap.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookSwap.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationsController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReservationFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "The message can be up to 500 characters long.";
                return RedirectToAction("Details", "Books", new { id = model.BookId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            try
            {
                await _reservationService.CreateAsync(model.BookId, userId, model.Message);
                TempData["Success"] = "The book is reserved for you! The seller will review your request.";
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