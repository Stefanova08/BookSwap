using BookSwap.Data;
using BookSwap.Services;
using NUnit.Framework;

namespace BookSwap.Tests
{
    [TestFixture]
    public class CategoryServiceTests
    {
        private ApplicationDbContext _context = null!;
        private CategoryService _service = null!;
        private TestData _data = null!;

        [SetUp]
        public async Task SetUp()
        {
            _context = TestDb.CreateContext();
            _data = await TestDb.SeedAsync(_context);
            _service = new CategoryService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetAllWithBookCountAsync_ReturnsCategoriesWithBookCounts()
        {
            var result = (await _service.GetAllWithBookCountAsync()).ToList();

            Assert.That(result.Select(c => c.Name), Is.EqualTo(new[] { "Fiction", "Science" }));
            Assert.That(result[0].BookCount, Is.EqualTo(2));
            Assert.That(result[1].BookCount, Is.EqualTo(1));
        }

        [Test]
        public async Task GetByIdWithBooksAsync_ReturnsCategoryWithItsBooks()
        {
            var result = await _service.GetByIdWithBooksAsync(_data.Fiction.Id);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Books.Count, Is.EqualTo(2));
        }

        [Test]
        public async Task GetByIdAsync_MissingId_ReturnsNull()
        {
            Assert.That(await _service.GetByIdAsync(9999), Is.Null);
        }

        [Test]
        public async Task CreateAsync_NewName_AddsTrimmedCategory()
        {
            await _service.CreateAsync("  History  ");

            Assert.That(_context.Categories.Any(c => c.Name == "History"), Is.True);
        }

        [Test]
        public void CreateAsync_ExistingName_ThrowsInvalidOperationException()
        {
            Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync("Fiction"));
        }

        [Test]
        public async Task UpdateAsync_NewName_RenamesCategory()
        {
            await _service.UpdateAsync(_data.Science.Id, "Popular Science");

            Assert.That(_data.Science.Name, Is.EqualTo("Popular Science"));
        }

        [Test]
        public async Task UpdateAsync_SameName_DoesNotThrow()
        {
            await _service.UpdateAsync(_data.Science.Id, "Science");

            Assert.That(_data.Science.Name, Is.EqualTo("Science"));
        }

        [Test]
        public void UpdateAsync_NameOfAnotherCategory_ThrowsInvalidOperationException()
        {
            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateAsync(_data.Science.Id, "Fiction"));
        }

        [Test]
        public void UpdateAsync_MissingCategory_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateAsync(9999, "History"));
        }

        [Test]
        public async Task DeleteAsync_EmptyCategory_RemovesIt()
        {
            await _service.CreateAsync("History");
            var history = _context.Categories.Single(c => c.Name == "History");

            await _service.DeleteAsync(history.Id);

            Assert.That(_context.Categories.Any(c => c.Name == "History"), Is.False);
        }

        [Test]
        public void DeleteAsync_CategoryWithBooks_ThrowsInvalidOperationException()
        {
            Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteAsync(_data.Fiction.Id));
        }

        [Test]
        public void DeleteAsync_MissingCategory_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteAsync(9999));
        }
    }
}
