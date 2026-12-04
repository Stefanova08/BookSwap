using System.Security.Claims;
using BookSwap.Infrastructure;
using BookSwap.Models;
using BookSwap.Services;
using BookSwap.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookSwap.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllAsync();
            return View(books);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        public async Task<IActionResult> Mine()
        {
            var books = await _bookService.GetBySellerAsync(GetUserId()!);
            return View(books);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new BookFormViewModel();
            await LoadDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model);
                return View(model);
            }

            var book = new Book
            {
                Title = model.Title,
                Author = model.Author,
                Price = model.Price,
                Condition = model.Condition,
                Description = model.Description,
                ImageUrl = model.ImageUrl,
                CategoryId = model.CategoryId,
                CityId = model.CityId,
                SellerId = GetUserId()
            };

            await _bookService.AddAsync(book);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            if (!CanManage(book))
            {
                return Forbid();
            }

            var model = new BookFormViewModel
            {
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                Condition = book.Condition,
                Description = book.Description,
                ImageUrl = book.ImageUrl,
                CategoryId = book.CategoryId,
                CityId = book.CityId
            };

            await LoadDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookFormViewModel model)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            if (!CanManage(book))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model);
                return View(model);
            }

            book.Title = model.Title;
            book.Author = model.Author;
            book.Price = model.Price;
            book.Condition = model.Condition;
            book.Description = model.Description;
            book.ImageUrl = model.ImageUrl;
            book.CategoryId = model.CategoryId;
            book.CityId = model.CityId;

            await _bookService.UpdateAsync(book);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            if (!CanManage(book))
            {
                return Forbid();
            }

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            if (!CanManage(book))
            {
                return Forbid();
            }

            await _bookService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        private bool CanManage(Book book)
        {
            return book.SellerId == GetUserId() || User.IsInRole(RoleSeeder.AdminRole);
        }

        private async Task LoadDropdownsAsync(BookFormViewModel model)
        {
            model.Categories = await _bookService.GetCategoriesAsync();
            model.Cities = await _bookService.GetCitiesAsync();
        }
    }
}
