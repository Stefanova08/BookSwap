using BookSwap.Data;
using BookSwap.Models;
using Microsoft.EntityFrameworkCore;

namespace BookSwap.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ApplicationDbContext _context;

        public FavoriteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ToggleAsync(string userId, int bookId)
        {
            var bookExists = await _context.Books.AnyAsync(b => b.Id == bookId);
            if (!bookExists)
            {
                throw new ArgumentException($"Book with id {bookId} does not exist.", nameof(bookId));
            }

            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.BookId == bookId);

            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();
                return false;
            }

            _context.Favorites.Add(new Favorite
            {
                UserId = userId,
                BookId = bookId,
                AddedOn = DateTime.Now
            });
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Book>> GetUserFavoritesAsync(string userId)
        {
            var favorites = await _context.Favorites
                .Where(f => f.UserId == userId)
                .Include(f => f.Book)
                    .ThenInclude(b => b.Category)
                .Include(f => f.Book)
                    .ThenInclude(b => b.City)
                .OrderByDescending(f => f.AddedOn)
                .ToListAsync();

            return favorites.Select(f => f.Book);
        }

        public async Task<HashSet<int>> GetFavoriteBookIdsAsync(string userId)
        {
            var ids = await _context.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => f.BookId)
                .ToListAsync();

            return ids.ToHashSet();
        }
    }
}
