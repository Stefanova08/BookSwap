using BookSwap.Data;
using BookSwap.Models;
using Microsoft.EntityFrameworkCore;

namespace BookSwap.Tests
{
    public static class TestDb
    {
        public static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        public static async Task<TestData> SeedAsync(ApplicationDbContext context)
        {
            var seller = new ApplicationUser { Id = "seller-1", UserName = "seller@test.bg", Email = "seller@test.bg", FirstName = "Ivan", LastName = "Petrov" };
            var buyer = new ApplicationUser { Id = "buyer-1", UserName = "buyer@test.bg", Email = "buyer@test.bg" };
            var other = new ApplicationUser { Id = "other-1", UserName = "other@test.bg", Email = "other@test.bg" };
            context.Users.AddRange(seller, buyer, other);

            var fiction = new Category { Name = "Fiction" };
            var science = new Category { Name = "Science" };
            context.Categories.AddRange(fiction, science);

            var sofia = new City { Name = "Sofia" };
            var varna = new City { Name = "Varna" };
            context.Cities.AddRange(sofia, varna);

            var hobbit = new Book
            {
                Title = "The Hobbit",
                Author = "J.R.R. Tolkien",
                Price = 12m,
                Category = fiction,
                City = sofia,
                SellerId = seller.Id,
                Status = BookStatus.Available,
                CreatedOn = DateTime.Now.AddDays(-3)
            };

            var cosmos = new Book
            {
                Title = "Cosmos",
                Author = "Carl Sagan",
                Price = 9m,
                Category = science,
                City = varna,
                SellerId = seller.Id,
                Status = BookStatus.Available,
                CreatedOn = DateTime.Now.AddDays(-2)
            };

            var dune = new Book
            {
                Title = "Dune",
                Author = "Frank Herbert",
                Price = 15m,
                Category = fiction,
                City = varna,
                SellerId = seller.Id,
                Status = BookStatus.Sold,
                CreatedOn = DateTime.Now.AddDays(-1)
            };

            context.Books.AddRange(hobbit, cosmos, dune);
            await context.SaveChangesAsync();

            return new TestData(seller, buyer, other, fiction, science, sofia, varna, hobbit, cosmos, dune);
        }
    }

    public record TestData(
        ApplicationUser Seller,
        ApplicationUser Buyer,
        ApplicationUser Other,
        Category Fiction,
        Category Science,
        City Sofia,
        City Varna,
        Book Hobbit,
        Book Cosmos,
        Book Dune);
}
