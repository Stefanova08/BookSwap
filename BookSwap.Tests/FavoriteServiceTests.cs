using BookSwap.Data;
using BookSwap.Services;
using NUnit.Framework;

namespace BookSwap.Tests
{
    [TestFixture]
    public class FavoriteServiceTests
    {
        private ApplicationDbContext _context = null!;
        private FavoriteService _service = null!;
        private TestData _data = null!;

        [SetUp]
        public async Task SetUp()
        {
            _context = TestDb.CreateContext();
            _data = await TestDb.SeedAsync(_context);
            _service = new FavoriteService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task ToggleAsync_BookNotFavorite_AddsItAndReturnsTrue()
        {
            var result = await _service.ToggleAsync(_data.Buyer.Id, _data.Hobbit.Id);

            Assert.That(result, Is.True);
            Assert.That(_context.Favorites.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task ToggleAsync_BookAlreadyFavorite_RemovesItAndReturnsFalse()
        {
            await _service.ToggleAsync(_data.Buyer.Id, _data.Hobbit.Id);

            var result = await _service.ToggleAsync(_data.Buyer.Id, _data.Hobbit.Id);

            Assert.That(result, Is.False);
            Assert.That(_context.Favorites, Is.Empty);
        }

        [Test]
        public void ToggleAsync_MissingBook_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() => _service.ToggleAsync(_data.Buyer.Id, 9999));
        }

        [Test]
        public async Task GetUserFavoritesAsync_ReturnsFavoriteBooksWithRelatedData()
        {
            await _service.ToggleAsync(_data.Buyer.Id, _data.Hobbit.Id);
            await _service.ToggleAsync(_data.Buyer.Id, _data.Cosmos.Id);

            var result = (await _service.GetUserFavoritesAsync(_data.Buyer.Id)).ToList();

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result.All(b => b.Category != null && b.City != null), Is.True);
        }

        [Test]
        public async Task GetUserFavoritesAsync_UserWithoutFavorites_ReturnsEmpty()
        {
            var result = await _service.GetUserFavoritesAsync(_data.Other.Id);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetFavoriteBookIdsAsync_ReturnsOnlyIdsOfThatUser()
        {
            await _service.ToggleAsync(_data.Buyer.Id, _data.Hobbit.Id);
            await _service.ToggleAsync(_data.Other.Id, _data.Cosmos.Id);

            var result = await _service.GetFavoriteBookIdsAsync(_data.Buyer.Id);

            Assert.That(result, Is.EquivalentTo(new[] { _data.Hobbit.Id }));
        }
    }
}
