using BookSwap.ViewModels;

namespace BookSwap.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserListItemViewModel>> GetAllAsync();
        Task SetAdminAsync(string userId, bool makeAdmin);
    }
}