using System.ComponentModel.DataAnnotations;

namespace BookSwap.ViewModels
{
    public class ReservationFormViewModel
    {
        public int BookId { get; set; }

        [StringLength(500, ErrorMessage = "The message can be up to 500 characters long.")]
        [Display(Name = "Message to the seller (optional)")]
        public string? Message { get; set; }
    }
}