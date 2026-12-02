using System.ComponentModel.DataAnnotations;

namespace BookSwap.ViewModels
{
    public class ReportFormViewModel
    {
        public int BookId { get; set; }

        public string BookTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please describe the problem.")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "The reason must be between 10 and 500 characters.")]
        [Display(Name = "What is wrong with this listing?")]
        public string Reason { get; set; } = null!;
    }
}
