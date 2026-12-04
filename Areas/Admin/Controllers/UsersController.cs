using System.Security.Claims;
using BookSwap.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookSwap.Areas.Admin.Controllers
{
    public class UsersController : AdminBaseController
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var users = await _userService.GetAllAsync();
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> SetAdmin(string id, bool makeAdmin)
        {
            if (id == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                TempData["Error"] = "You cannot change your own role.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _userService.SetAdminAsync(id, makeAdmin);
                TempData["Success"] = makeAdmin
                    ? "The user is now an administrator."
                    : "The user is no longer an administrator.";
            }
            catch (ArgumentException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}