using BookSwap.Models;

namespace BookSwap.ViewModels
{
    public class SellerProfileViewModel
    {
        public string SellerId { get; set; } = null!;

        public string DisplayName { get; set; } = null!;

        public double? AverageRating { get; set; }

        public IEnumerable<Book> Books { get; set; } = new List<Book>();

        public IEnumerable<Review> Reviews { get; set; } = new List<Review>();

        public bool CanReview { get; set; }
    }
}