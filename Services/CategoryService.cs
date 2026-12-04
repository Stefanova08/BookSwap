using BookSwap.Data;
using BookSwap.Models;
using BookSwap.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BookSwap.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryViewModel>> GetAllWithBookCountAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new CategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    BookCount = c.Books.Count
                })
                .ToListAsync();
        }

        public async Task<Category?> GetByIdWithBooksAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Books)
                    .ThenInclude(b => b.City)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task CreateAsync(string name)
        {
            var trimmed = name.Trim();
            await EnsureNameIsUniqueAsync(trimmed, excludeId: null);

            _context.Categories.Add(new Category { Name = trimmed });
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, string name)
        {
            var category = await _context.Categories.FindAsync(id)
                ?? throw new ArgumentException($"Category with id {id} does not exist.", nameof(id));

            var trimmed = name.Trim();
            await EnsureNameIsUniqueAsync(trimmed, excludeId: id);

            category.Name = trimmed;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Books)
                .FirstOrDefaultAsync(c => c.Id == id)
                ?? throw new ArgumentException($"Category with id {id} does not exist.", nameof(id));

            if (category.Books.Any())
            {
                throw new InvalidOperationException(
                    $"The category \"{category.Name}\" has {category.Books.Count} book(s) and cannot be deleted.");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        private async Task EnsureNameIsUniqueAsync(string name, int? excludeId)
        {
            var exists = await _context.Categories
                .AnyAsync(c => c.Name == name && c.Id != excludeId);

            if (exists)
            {
                throw new InvalidOperationException($"A category named \"{name}\" already exists.");
            }
        }
    }
}