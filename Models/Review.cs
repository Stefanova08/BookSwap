using System.ComponentModel.DataAnnotations;
using BookSwap.Data;

namespace BookSwap.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public string SellerId { get; set; } = null!;
        public ApplicationUser Seller { get; set; } = null!;

        [Required]
        public string ReviewerId { get; set; } = null!;
        public ApplicationUser Reviewer { get; set; } = null!;

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(500)]
        public string? Comment { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
