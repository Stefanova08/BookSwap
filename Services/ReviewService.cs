using BookSwap.Data;
using BookSwap.Models;
using Microsoft.EntityFrameworkCore;

namespace BookSwap.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _context;

        public ReviewService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(string sellerId, string reviewerId, int rating, string? comment)
        {
            if (rating < 1 || rating > 5)
            {
                throw new InvalidOperationException("The rating must be between 1 and 5.");
            }

            if (sellerId == reviewerId)
            {
                throw new InvalidOperationException("You cannot review yourself.");
            }

            if (!await HasBoughtFromAsync(sellerId, reviewerId))
            {
                throw new InvalidOperationException("You can only review sellers you have bought a book from.");
            }

            if (await HasReviewedAsync(sellerId, reviewerId))
            {
                throw new InvalidOperationException("You have already reviewed this seller.");
            }

            _context.Reviews.Add(new Review
            {
                SellerId = sellerId,
                ReviewerId = reviewerId,
                Rating = rating,
                Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
                CreatedOn = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        public async Task<string> DeleteAsync(int reviewId, string userId, bool isAdmin)
        {
            var review = await _context.Reviews.FindAsync(reviewId)
                ?? throw new ArgumentException($"Review with id {reviewId} does not exist.", nameof(reviewId));

            if (review.ReviewerId != userId && !isAdmin)
            {
                throw new UnauthorizedAccessException("You can only delete your own reviews.");
            }

            var sellerId = review.SellerId;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return sellerId;
        }

        public async Task<bool> CanReviewAsync(string sellerId, string reviewerId)
        {
            return sellerId != reviewerId
                && await HasBoughtFromAsync(sellerId, reviewerId)
                && !await HasReviewedAsync(sellerId, reviewerId);
        }

        public async Task<IEnumerable<Review>> GetForSellerAsync(string sellerId)
        {
            return await _context.Reviews
                .Where(r => r.SellerId == sellerId)
                .Include(r => r.Reviewer)
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task<double?> GetAverageRatingAsync(string sellerId)
        {
            return await _context.Reviews
                .Where(r => r.SellerId == sellerId)
                .Select(r => (double?)r.Rating)
                .AverageAsync();
        }

        private Task<bool> HasBoughtFromAsync(string sellerId, string buyerId)
        {
            return _context.Reservations.AnyAsync(r =>
                r.BuyerId == buyerId &&
                r.Status == ReservationStatus.Accepted &&
                r.Book.SellerId == sellerId);
        }

        private Task<bool> HasReviewedAsync(string sellerId, string reviewerId)
        {
            return _context.Reviews.AnyAsync(r => r.SellerId == sellerId && r.ReviewerId == reviewerId);
        }
    }
}