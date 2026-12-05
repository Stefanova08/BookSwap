using System.ComponentModel.DataAnnotations;

namespace BookSwap.ViewModels
{
    public class CategoryFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 50 characters.")]
        public string Name { get; set; } = null!;
    }
}