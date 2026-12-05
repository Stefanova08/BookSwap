using BookSwap.Infrastructure;
using BookSwap.Models;

namespace BookSwap.ViewModels
{
    public class BooksIndexViewModel
    {
        public BookQueryViewModel Query { get; set; } = new();

        public PagedResult<Book> Result { get; set; } = null!;

        public IEnumerable<Category> Categories { get; set; } = new List<Category>();

        public IEnumerable<City> Cities { get; set; } = new List<City>();
    }
}