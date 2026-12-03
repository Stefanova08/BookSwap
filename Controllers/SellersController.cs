using System.Security.Claims;
using BookSwap.Data;
using BookSwap.Infrastructure;
using BookSwap.Services;
using BookSwap.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BookSwap.Controllers
{
    public class SellersController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IBookService _bookService;
        private readonly UserManager<ApplicationUser> _userManager;

        public SellersController(
            IReviewService reviewService,
            IBookService bookService,
            UserManager<ApplicationUser> userManager)
        {
            _reviewService = reviewService;
            _bookService = bookService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Profile(string id)
        {
            var seller = await _userManager.FindByIdAsync(id);
            if (seller == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var model = new SellerProfileViewModel
            {
                SellerId = seller.Id,
                DisplayName = seller.GetDisplayName(),
                AverageRating = await _reviewService.GetAverageRatingAsync(seller.Id),
                Books = await _bookService.GetBySellerAsync(seller.Id),
                Reviews = await _reviewService.GetForSellerAsync(seller.Id),
                CanReview = currentUserId != null
                    && await _reviewService.CanReviewAsync(seller.Id, currentUserId)
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Review(ReviewFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please choose a rating between 1 and 5 (comment up to 500 characters).";
                return RedirectToAction(nameof(Profile), new { id = model.SellerId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            try
            {
                await _reviewService.CreateAsync(model.SellerId, userId, model.Rating, model.Comment);
                TempData["Success"] = "Thank you for your review!";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Profile), new { id = model.SellerId });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            try
            {
                var sellerId = await _reviewService.DeleteAsync(id, userId, User.IsInRole(RoleSeeder.AdminRole));
                TempData["Success"] = "The review was deleted.";
                return RedirectToAction(nameof(Profile), new { id = sellerId });
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}