using System.ComponentModel.DataAnnotations;

namespace BookSwap.ViewModels
{
    public enum BookSorting
    {
        [Display(Name = "Newest first")]
        Newest = 0,

        [Display(Name = "Price: low to high")]
        PriceAsc = 1,

        [Display(Name = "Price: high to low")]
        PriceDesc = 2,

        [Display(Name = "Title (A-Z)")]
        Title = 3
    }
}