using BookSwap.Models;

namespace BookSwap.Services
{
    public interface IFavoriteService
    {
        Task<bool> ToggleAsync(string userId, int bookId);

        Task<IEnumerable<Book>> GetUserFavoritesAsync(string userId);

        Task<HashSet<int>> GetFavoriteBookIdsAsync(string userId);
    }
}
