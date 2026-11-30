using System.Security.Claims;
using BookSwap.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookSwap.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var books = await _favoriteService.GetUserFavoritesAsync(userId);
            ViewBag.FavoriteIds = await _favoriteService.GetFavoriteBookIdsAsync(userId);

            return View(books);
        }

        [HttpPost]
        public async Task<IActionResult> Toggle(int bookId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            try
            {
                var isFavorite = await _favoriteService.ToggleAsync(userId, bookId);
                return Json(new { isFavorite });
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }
    }
}
