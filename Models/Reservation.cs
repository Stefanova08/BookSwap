using System.ComponentModel.DataAnnotations;
using BookSwap.Data;

namespace BookSwap.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        [Required]
        public string BuyerId { get; set; } = null!;
        public ApplicationUser Buyer { get; set; } = null!;

        [MaxLength(500)]
        public string? Message { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        public DateTime CreatedOn { get; set; }
    }
}
