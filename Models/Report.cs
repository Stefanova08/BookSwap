using System.ComponentModel.DataAnnotations;
using BookSwap.Data;

namespace BookSwap.Models
{
    public class Report
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        [Required]
        public string ReporterId { get; set; } = null!;
        public ApplicationUser Reporter { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = null!;

        public bool IsResolved { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
