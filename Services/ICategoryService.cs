using BookSwap.Models;
using BookSwap.ViewModels;

namespace BookSwap.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryViewModel>> GetAllWithBookCountAsync();
        Task<Category?> GetByIdWithBooksAsync(int id);

        Task<Category?> GetByIdAsync(int id);

        Task CreateAsync(string name);

        Task UpdateAsync(int id, string name);

        Task DeleteAsync(int id);
    }
}