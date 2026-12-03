using System.Security.Claims;
using BookSwap.Data;
using BookSwap.Infrastructure;
using BookSwap.Services;
using BookSwap.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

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
    }
}