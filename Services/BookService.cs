using BookSwap.Data;
using BookSwap.Models;
using Microsoft.EntityFrameworkCore;
using BookSwap.Infrastructure;
using BookSwap.ViewModels;

namespace BookSwap.Services
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;

        public BookService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.Category)
                .Include(b => b.City)
                .OrderByDescending(b => b.CreatedOn)
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Category)
                .Include(b => b.City)
                .Include(b => b.Seller)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddAsync(Book book)
        {
            book.CreatedOn = DateTime.Now;
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<City>> GetCitiesAsync()
        {
            return await _context.Cities
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetLatestAsync(int count)
        {
            return await _context.Books
                .Include(b => b.Category)
                .Include(b => b.City)
                .OrderByDescending(b => b.CreatedOn)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetBySellerAsync(string sellerId)
        {
            return await _context.Books
                .Where(b => b.SellerId == sellerId)
                .Include(b => b.Category)
                .Include(b => b.City)
                .OrderByDescending(b => b.CreatedOn)
                .ToListAsync();
        }

        public async Task<PagedResult<Book>> SearchAsync(BookQueryViewModel query)
        {
            var books = _context.Books
                .Include(b => b.Category)
                .Include(b => b.City)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                books = books.Where(b => b.Title.Contains(term) || b.Author.Contains(term));
            }

            if (query.CategoryId.HasValue)
            {
                books = books.Where(b => b.CategoryId == query.CategoryId.Value);
            }

            if (query.CityId.HasValue)
            {
                books = books.Where(b => b.CityId == query.CityId.Value);
            }

            if (query.Condition.HasValue)
            {
                books = books.Where(b => b.Condition == query.Condition.Value);
            }

            if (query.MinPrice.HasValue)
            {
                books = books.Where(b => b.Price >= query.MinPrice.Value);
            }

            if (query.MaxPrice.HasValue)
            {
                books = books.Where(b => b.Price <= query.MaxPrice.Value);
            }

            if (query.OnlyAvailable)
            {
                books = books.Where(b => b.Status == BookStatus.Available);
            }

            books = query.Sort switch
            {
                BookSorting.PriceAsc => books.OrderBy(b => b.Price),
                BookSorting.PriceDesc => books.OrderByDescending(b => b.Price),
                BookSorting.Title => books.OrderBy(b => b.Title),
                _ => books.OrderByDescending(b => b.CreatedOn)
            };

            var totalCount = await books.CountAsync();
            var page = Math.Max(1, query.Page);

            var items = await books
                .Skip((page - 1) * BookQueryViewModel.PageSize)
                .Take(BookQueryViewModel.PageSize)
                .ToListAsync();

            return new PagedResult<Book>(items, totalCount, page, BookQueryViewModel.PageSize);
        }
    }
}