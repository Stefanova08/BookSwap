using BookSwap.Models;

namespace BookSwap.Services
{
    public interface IReviewService
    {
        Task CreateAsync(string sellerId, string reviewerId, int rating, string? comment);

        Task<bool> CanReviewAsync(string sellerId, string reviewerId);

        Task<IEnumerable<Review>> GetForSellerAsync(string sellerId);

        Task<double?> GetAverageRatingAsync(string sellerId);

        Task<string> DeleteAsync(int reviewId, string userId, bool isAdmin);
    }
}