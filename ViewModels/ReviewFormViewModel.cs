using System.ComponentModel.DataAnnotations;

namespace BookSwap.ViewModels
{
    public class ReviewFormViewModel
    {
        [Required]
        public string SellerId { get; set; } = null!;

        [Range(1, 5, ErrorMessage = "Please choose a rating between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(500, ErrorMessage = "The comment can be up to 500 characters long.")]
        public string? Comment { get; set; }
    }
}