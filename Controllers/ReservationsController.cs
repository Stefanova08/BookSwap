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

        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();

            var model = new MyReservationsViewModel
            {
                AsBuyer = await _reservationService.GetByBuyerAsync(userId),
                AsSeller = await _reservationService.GetForSellerAsync(userId)
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReservationFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "The message can be up to 500 characters long.";
                return RedirectToAction("Details", "Books", new { id = model.BookId });
            }

            try
            {
                await _reservationService.CreateAsync(model.BookId, GetUserId(), model.Message);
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

        [HttpPost]
        public Task<IActionResult> Accept(int id)
        {
            return HandleAsync(
                () => _reservationService.AcceptAsync(id, GetUserId()),
                "Reservation accepted. The book is now marked as sold.");
        }

        [HttpPost]
        public Task<IActionResult> Reject(int id)
        {
            return HandleAsync(
                () => _reservationService.RejectAsync(id, GetUserId()),
                "Reservation rejected. The book is available again.");
        }

        [HttpPost]
        public Task<IActionResult> Cancel(int id)
        {
            return HandleAsync(
                () => _reservationService.CancelAsync(id, GetUserId()),
                "Your reservation was cancelled.");
        }

        private async Task<IActionResult> HandleAsync(Func<Task> action, string successMessage)
        {
            try
            {
                await action();
                TempData["Success"] = successMessage;
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }
    }
}
