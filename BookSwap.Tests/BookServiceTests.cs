using BookSwap.Data;
using BookSwap.Models;
using BookSwap.Services;
using BookSwap.ViewModels;
using NUnit.Framework;

namespace BookSwap.Tests
{
    [TestFixture]
    public class BookServiceTests
    {
        private ApplicationDbContext _context = null!;
        private BookService _service = null!;
        private TestData _data = null!;

        [SetUp]
        public async Task SetUp()
        {
            _context = TestDb.CreateContext();
            _data = await TestDb.SeedAsync(_context);
            _service = new BookService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetAllAsync_ReturnsAllBooks_NewestFirst()
        {
            var result = (await _service.GetAllAsync()).ToList();

            Assert.That(result, Has.Count.EqualTo(3));
            Assert.That(result.First().Title, Is.EqualTo("Dune"));
        }

        [Test]
        public async Task GetByIdAsync_ExistingId_ReturnsBookWithRelatedData()
        {
            var result = await _service.GetByIdAsync(_data.Hobbit.Id);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Title, Is.EqualTo("The Hobbit"));
            Assert.That(result.Category.Name, Is.EqualTo("Fiction"));
            Assert.That(result.City.Name, Is.EqualTo("Sofia"));
            Assert.That(result.Seller!.Email, Is.EqualTo("seller@test.bg"));
        }

        [Test]
        public async Task GetByIdAsync_MissingId_ReturnsNull()
        {
            var result = await _service.GetByIdAsync(9999);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task AddAsync_SavesBookAndSetsCreatedOn()
        {
            var book = new Book
            {
                Title = "Sapiens",
                Author = "Yuval Noah Harari",
                Price = 14m,
                CategoryId = _data.Science.Id,
                CityId = _data.Sofia.Id,
                SellerId = _data.Seller.Id
            };

            await _service.AddAsync(book);

            Assert.That(_context.Books.Count(), Is.EqualTo(4));
            Assert.That(book.CreatedOn, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromMinutes(1)));
        }

        [Test]
        public async Task UpdateAsync_SavesChanges()
        {
            _data.Hobbit.Price = 20m;

            await _service.UpdateAsync(_data.Hobbit);

            var updated = await _context.Books.FindAsync(_data.Hobbit.Id);
            Assert.That(updated!.Price, Is.EqualTo(20m));
        }

        [Test]
        public async Task DeleteAsync_ExistingId_RemovesBook()
        {
            await _service.DeleteAsync(_data.Hobbit.Id);

            Assert.That(_context.Books.Count(), Is.EqualTo(2));
            Assert.That(_context.Books.Any(b => b.Id == _data.Hobbit.Id), Is.False);
        }

        [Test]
        public async Task DeleteAsync_MissingId_DoesNothing()
        {
            await _service.DeleteAsync(9999);

            Assert.That(_context.Books.Count(), Is.EqualTo(3));
        }

        [Test]
        public async Task GetCategoriesAsync_ReturnsCategoriesOrderedByName()
        {
            var result = (await _service.GetCategoriesAsync()).Select(c => c.Name).ToList();

            Assert.That(result, Is.EqualTo(new[] { "Fiction", "Science" }));
        }

        [Test]
        public async Task GetCitiesAsync_ReturnsCitiesOrderedByName()
        {
            var result = (await _service.GetCitiesAsync()).Select(c => c.Name).ToList();

            Assert.That(result, Is.EqualTo(new[] { "Sofia", "Varna" }));
        }

        [Test]
        public async Task GetLatestAsync_ReturnsRequestedNumberOfNewestBooks()
        {
            var result = (await _service.GetLatestAsync(2)).Select(b => b.Title).ToList();

            Assert.That(result, Is.EqualTo(new[] { "Dune", "Cosmos" }));
        }

        [Test]
        public async Task GetBySellerAsync_ReturnsOnlyBooksOfThatSeller()
        {
            var sellerBooks = await _service.GetBySellerAsync(_data.Seller.Id);
            var buyerBooks = await _service.GetBySellerAsync(_data.Buyer.Id);

            Assert.That(sellerBooks.Count(), Is.EqualTo(3));
            Assert.That(buyerBooks, Is.Empty);
        }

        [Test]
        public async Task SearchAsync_WithoutFilters_ReturnsAllBooks()
        {
            var result = await _service.SearchAsync(new BookQueryViewModel());

            Assert.That(result.TotalCount, Is.EqualTo(3));
            Assert.That(result.Page, Is.EqualTo(1));
        }

        [Test]
        public async Task SearchAsync_BySearchTerm_MatchesTitle()
        {
            var result = await _service.SearchAsync(new BookQueryViewModel { Search = "Hobbit" });

            Assert.That(result.Items.Single().Title, Is.EqualTo("The Hobbit"));
        }

        [Test]
        public async Task SearchAsync_BySearchTerm_MatchesAuthor()
        {
            var result = await _service.SearchAsync(new BookQueryViewModel { Search = "Sagan" });

            Assert.That(result.Items.Single().Title, Is.EqualTo("Cosmos"));
        }

        [Test]
        public async Task SearchAsync_ByCategoryAndCity_ReturnsMatchingBooks()
        {
            var result = await _service.SearchAsync(new BookQueryViewModel
            {
                CategoryId = _data.Fiction.Id,
                CityId = _data.Varna.Id
            });

            Assert.That(result.Items.Single().Title, Is.EqualTo("Dune"));
        }

        [Test]
        public async Task SearchAsync_ByPriceRange_ReturnsBooksInRange()
        {
            var result = await _service.SearchAsync(new BookQueryViewModel { MinPrice = 10m, MaxPrice = 13m });

            Assert.That(result.Items.Single().Title, Is.EqualTo("The Hobbit"));
        }

        [Test]
        public async Task SearchAsync_OnlyAvailable_ExcludesSoldBooks()
        {
            var result = await _service.SearchAsync(new BookQueryViewModel { OnlyAvailable = true });

            Assert.That(result.TotalCount, Is.EqualTo(2));
            Assert.That(result.Items.Any(b => b.Status == BookStatus.Sold), Is.False);
        }

        [Test]
        public async Task SearchAsync_SortByPriceAscending_ReturnsCheapestFirst()
        {
            var result = await _service.SearchAsync(new BookQueryViewModel { Sort = BookSorting.PriceAsc });

            Assert.That(result.Items.Select(b => b.Title), Is.EqualTo(new[] { "Cosmos", "The Hobbit", "Dune" }));
        }

        [Test]
        public async Task SearchAsync_SortByPriceDescending_ReturnsMostExpensiveFirst()
        {
            var result = await _service.SearchAsync(new BookQueryViewModel { Sort = BookSorting.PriceDesc });

            Assert.That(result.Items.Select(b => b.Title), Is.EqualTo(new[] { "Dune", "The Hobbit", "Cosmos" }));
        }

        [Test]
        public async Task SearchAsync_SortByTitle_ReturnsAlphabeticalOrder()
        {
            var result = await _service.SearchAsync(new BookQueryViewModel { Sort = BookSorting.Title });

            Assert.That(result.Items.Select(b => b.Title), Is.EqualTo(new[] { "Cosmos", "Dune", "The Hobbit" }));
        }

        [Test]
        public async Task SearchAsync_SecondPage_ReturnsRemainingBooks()
        {
            for (var i = 1; i <= 7; i++)
            {
                _context.Books.Add(new Book
                {
                    Title = $"Extra book {i}",
                    Author = "Test Author",
                    Price = 5m,
                    CategoryId = _data.Fiction.Id,
                    CityId = _data.Sofia.Id,
                    SellerId = _data.Seller.Id,
                    CreatedOn = DateTime.Now.AddDays(-10 - i)
                });
            }
            await _context.SaveChangesAsync();

            var result = await _service.SearchAsync(new BookQueryViewModel { Page = 2 });

            Assert.That(result.TotalCount, Is.EqualTo(10));
            Assert.That(result.TotalPages, Is.EqualTo(2));
            Assert.That(result.Items.Count(), Is.EqualTo(4));
            Assert.That(result.HasPrevious, Is.True);
            Assert.That(result.HasNext, Is.False);
        }

        [Test]
        public async Task SearchAsync_InvalidPage_ReturnsFirstPage()
        {
            var result = await _service.SearchAsync(new BookQueryViewModel { Page = -5 });

            Assert.That(result.Page, Is.EqualTo(1));
            Assert.That(result.Items.Count(), Is.EqualTo(3));
        }
    }
}
