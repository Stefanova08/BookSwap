using System.ComponentModel.DataAnnotations;
using BookSwap.Models;

namespace BookSwap.ViewModels
{
    public class BookQueryViewModel
    {
        public const int PageSize = 6;

        [StringLength(100)]
        [Display(Name = "Title or author")]
        public string? Search { get; set; }

        [Display(Name = "Category")]
        public int? CategoryId { get; set; }

        [Display(Name = "City")]
        public int? CityId { get; set; }

        public BookCondition? Condition { get; set; }

        [Range(0, 10000)]
        [Display(Name = "Min price")]
        public decimal? MinPrice { get; set; }

        [Range(0, 10000)]
        [Display(Name = "Max price")]
        public decimal? MaxPrice { get; set; }

        [Display(Name = "Only available")]
        public bool OnlyAvailable { get; set; }

        [Display(Name = "Sort by")]
        public BookSorting Sort { get; set; } = BookSorting.Newest;

        public int Page { get; set; } = 1;

        public Dictionary<string, string> ToRouteValues(int page)
        {
            var values = new Dictionary<string, string>
            {
                ["Query.Page"] = page.ToString(),
                ["Query.Sort"] = ((int)Sort).ToString()
            };

            if (!string.IsNullOrWhiteSpace(Search)) values["Query.Search"] = Search;
            if (CategoryId.HasValue) values["Query.CategoryId"] = CategoryId.Value.ToString();
            if (CityId.HasValue) values["Query.CityId"] = CityId.Value.ToString();
            if (Condition.HasValue) values["Query.Condition"] = ((int)Condition.Value).ToString();
            if (MinPrice.HasValue) values["Query.MinPrice"] = MinPrice.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (MaxPrice.HasValue) values["Query.MaxPrice"] = MaxPrice.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (OnlyAvailable) values["Query.OnlyAvailable"] = "true";

            return values;
        }
    }
}