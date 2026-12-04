using BookSwap.Data;
using BookSwap.Infrastructure;
using BookSwap.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookSwap.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IEnumerable<UserListItemViewModel>> GetAllAsync()
        {
            var adminIds = (await _userManager.GetUsersInRoleAsync(RoleSeeder.AdminRole))
                .Select(u => u.Id)
                .ToHashSet();

            var booksPerUser = await _context.Books
                .Where(b => b.SellerId != null)
                .GroupBy(b => b.SellerId!)
                .Select(g => new { SellerId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.SellerId, x => x.Count);

            var users = await _context.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            return users.Select(u => new UserListItemViewModel
            {
                Id = u.Id,
                Email = u.Email ?? string.Empty,
                DisplayName = u.GetDisplayName(),
                IsAdmin = adminIds.Contains(u.Id),
                BooksCount = booksPerUser.GetValueOrDefault(u.Id)
            });
        }

        public async Task SetAdminAsync(string userId, bool makeAdmin)
        {
            var user = await _userManager.FindByIdAsync(userId)
                ?? throw new ArgumentException($"User with id {userId} does not exist.", nameof(userId));

            var isAdmin = await _userManager.IsInRoleAsync(user, RoleSeeder.AdminRole);

            if (makeAdmin && !isAdmin)
            {
                await _userManager.AddToRoleAsync(user, RoleSeeder.AdminRole);
            }
            else if (!makeAdmin && isAdmin)
            {
                await _userManager.RemoveFromRoleAsync(user, RoleSeeder.AdminRole);
            }
        }
    }
}