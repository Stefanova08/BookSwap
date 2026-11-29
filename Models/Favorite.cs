using BookSwap.Data;

namespace BookSwap.Models
{
    public class Favorite
    {
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public DateTime AddedOn { get; set; }
    }
}
