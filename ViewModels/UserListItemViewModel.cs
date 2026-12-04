namespace BookSwap.ViewModels
{
    public class UserListItemViewModel
    {
        public string Id { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string DisplayName { get; set; } = null!;

        public bool IsAdmin { get; set; }

        public int BooksCount { get; set; }
    }
}