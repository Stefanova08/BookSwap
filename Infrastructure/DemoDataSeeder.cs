using BookSwap.Data;
using BookSwap.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookSwap.Infrastructure
{
    public static class DemoDataSeeder
    {
        public const string DemoPassword = "User123";

        private static readonly string[] CategoryNames =
        {
            "Fiction", "Science", "History", "Fantasy", "Romance", "Children", "Biography", "Self-help"
        };

        private static readonly string[] CityNames =
        {
            "Sofia", "Plovdiv", "Varna", "Burgas", "Ruse", "Stara Zagora", "Veliko Tarnovo", "Blagoevgrad"
        };

        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await SeedCategoriesAsync(context);
            await SeedCitiesAsync(context);

            if (await userManager.FindByEmailAsync("ivan@bookswap.bg") != null)
            {
                return; 
            }

            var ivan = await CreateUserAsync(userManager, "ivan@bookswap.bg", "Ivan", "Petrov");
            var elena = await CreateUserAsync(userManager, "elena@bookswap.bg", "Elena", "Dimitrova");
            var georgi = await CreateUserAsync(userManager, "georgi@bookswap.bg", "Georgi", "Ivanov");

            var categories = await context.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);
            var cities = await context.Cities.ToDictionaryAsync(c => c.Name, c => c.Id);
            var conditions = Enum.GetValues<BookCondition>();

            var bookData = new[]
            {
                (Title: "Under the Yoke", Author: "Ivan Vazov", Price: 9.50m, Category: "Fiction", City: "Sofia", Seller: ivan),
                (Title: "Pride and Prejudice", Author: "Jane Austen", Price: 7.00m, Category: "Romance", City: "Sofia", Seller: ivan),
                (Title: "1984", Author: "George Orwell", Price: 8.90m, Category: "Fiction", City: "Plovdiv", Seller: ivan),
                (Title: "The Hobbit", Author: "J.R.R. Tolkien", Price: 12.00m, Category: "Fantasy", City: "Plovdiv", Seller: ivan),
                (Title: "A Brief History of Time", Author: "Stephen Hawking", Price: 11.50m, Category: "Science", City: "Varna", Seller: elena),
                (Title: "Sapiens", Author: "Yuval Noah Harari", Price: 14.00m, Category: "History", City: "Varna", Seller: elena),
                (Title: "The Little Prince", Author: "Antoine de Saint-Exupery", Price: 5.00m, Category: "Children", City: "Burgas", Seller: elena),
                (Title: "Steve Jobs", Author: "Walter Isaacson", Price: 13.20m, Category: "Biography", City: "Ruse", Seller: elena),
                (Title: "Atomic Habits", Author: "James Clear", Price: 10.00m, Category: "Self-help", City: "Sofia", Seller: georgi),
                (Title: "Dune", Author: "Frank Herbert", Price: 15.00m, Category: "Fantasy", City: "Stara Zagora", Seller: georgi),
                (Title: "Cosmos", Author: "Carl Sagan", Price: 9.00m, Category: "Science", City: "Veliko Tarnovo", Seller: georgi),
                (Title: "The Diary of a Young Girl", Author: "Anne Frank", Price: 6.50m, Category: "History", City: "Blagoevgrad", Seller: georgi)
            };

            var books = bookData.Select((b, i) => new Book
            {
                Title = b.Title,
                Author = b.Author,
                Price = b.Price,
                Condition = conditions[i % conditions.Length],
                Description = $"\"{b.Title}\" by {b.Author}. Well kept, from a home library. Pick-up in {b.City}.",
                CategoryId = categories[b.Category],
                CityId = cities[b.City],
                SellerId = b.Seller.Id,
                Status = BookStatus.Available,
                CreatedOn = DateTime.Now.AddDays(-(bookData.Length - i))
            }).ToList();

            context.Books.AddRange(books);
            await context.SaveChangesAsync();

            var hobbit = books.Single(b => b.Title == "The Hobbit");
            hobbit.Status = BookStatus.Sold;
            context.Reservations.Add(new Reservation
            {
                BookId = hobbit.Id,
                BuyerId = elena.Id,
                Message = "Hi! I can pick it up on Saturday.",
                Status = ReservationStatus.Accepted,
                CreatedOn = DateTime.Now.AddDays(-3)
            });
            context.Reviews.Add(new Review
            {
                SellerId = ivan.Id,
                ReviewerId = elena.Id,
                Rating = 5,
                Comment = "The book was exactly as described. Friendly and on time!",
                CreatedOn = DateTime.Now.AddDays(-2)
            });

            var sapiens = books.Single(b => b.Title == "Sapiens");
            sapiens.Status = BookStatus.Reserved;
            context.Reservations.Add(new Reservation
            {
                BookId = sapiens.Id,
                BuyerId = georgi.Id,
                Message = "Is it possible to meet near the Sea Garden?",
                Status = ReservationStatus.Pending,
                CreatedOn = DateTime.Now.AddDays(-1)
            });

            context.Favorites.AddRange(
                new Favorite { UserId = georgi.Id, BookId = books.Single(b => b.Title == "1984").Id, AddedOn = DateTime.Now },
                new Favorite { UserId = elena.Id, BookId = books.Single(b => b.Title == "Dune").Id, AddedOn = DateTime.Now });

            await context.SaveChangesAsync();
        }

        private static async Task SeedCategoriesAsync(ApplicationDbContext context)
        {
            var existing = await context.Categories.Select(c => c.Name).ToListAsync();
            foreach (var name in CategoryNames.Except(existing))
            {
                context.Categories.Add(new Category { Name = name });
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedCitiesAsync(ApplicationDbContext context)
        {
            var existing = await context.Cities.Select(c => c.Name).ToListAsync();
            foreach (var name in CityNames.Except(existing))
            {
                context.Cities.Add(new City { Name = name });
            }

            await context.SaveChangesAsync();
        }

        private static async Task<ApplicationUser> CreateUserAsync(
            UserManager<ApplicationUser> userManager, string email, string firstName, string lastName)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, DemoPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Seeding user {email} failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            return user;
        }
    }
}
