using BookSwap.Data;
using BookSwap.Models;
using BookSwap.Services;
using NUnit.Framework;

namespace BookSwap.Tests
{
    [TestFixture]
    public class ReviewServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ReviewService _service = null!;
        private TestData _data = null!;

        [SetUp]
        public async Task SetUp()
        {
            _context = TestDb.CreateContext();
            _data = await TestDb.SeedAsync(_context);
            _service = new ReviewService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private async Task AddAcceptedReservationAsync(Book book, ApplicationUser buyer)
        {
            _context.Reservations.Add(new Reservation
            {
                BookId = book.Id,
                BuyerId = buyer.Id,
                Status = ReservationStatus.Accepted,
                CreatedOn = DateTime.Now
            });
            await _context.SaveChangesAsync();
        }

        [Test]
        public async Task CreateAsync_BuyerWithAcceptedReservation_CreatesReview()
        {
            await AddAcceptedReservationAsync(_data.Hobbit, _data.Buyer);

            await _service.CreateAsync(_data.Seller.Id, _data.Buyer.Id, 5, "  Great seller!  ");

            var review = _context.Reviews.Single();
            Assert.That(review.Rating, Is.EqualTo(5));
            Assert.That(review.Comment, Is.EqualTo("Great seller!"));
        }

        [TestCase(0)]
        [TestCase(6)]
        public async Task CreateAsync_InvalidRating_ThrowsInvalidOperationException(int rating)
        {
            await AddAcceptedReservationAsync(_data.Hobbit, _data.Buyer);

            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(_data.Seller.Id, _data.Buyer.Id, rating, null));
        }

        [Test]
        public void CreateAsync_ReviewYourself_ThrowsInvalidOperationException()
        {
            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(_data.Seller.Id, _data.Seller.Id, 5, null));
        }

        [Test]
        public void CreateAsync_WithoutPurchase_ThrowsInvalidOperationException()
        {
            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(_data.Seller.Id, _data.Other.Id, 5, null));
        }

        [Test]
        public async Task CreateAsync_SecondReviewForSameSeller_ThrowsInvalidOperationException()
        {
            await AddAcceptedReservationAsync(_data.Hobbit, _data.Buyer);
            await _service.CreateAsync(_data.Seller.Id, _data.Buyer.Id, 5, null);

            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(_data.Seller.Id, _data.Buyer.Id, 4, null));
        }

        [Test]
        public async Task CanReviewAsync_BuyerWithPurchase_ReturnsTrue()
        {
            await AddAcceptedReservationAsync(_data.Hobbit, _data.Buyer);

            Assert.That(await _service.CanReviewAsync(_data.Seller.Id, _data.Buyer.Id), Is.True);
        }

        [Test]
        public async Task CanReviewAsync_UserWithoutPurchase_ReturnsFalse()
        {
            Assert.That(await _service.CanReviewAsync(_data.Seller.Id, _data.Other.Id), Is.False);
        }

        [Test]
        public async Task CanReviewAsync_AlreadyReviewed_ReturnsFalse()
        {
            await AddAcceptedReservationAsync(_data.Hobbit, _data.Buyer);
            await _service.CreateAsync(_data.Seller.Id, _data.Buyer.Id, 5, null);

            Assert.That(await _service.CanReviewAsync(_data.Seller.Id, _data.Buyer.Id), Is.False);
        }

        [Test]
        public async Task GetForSellerAsync_ReturnsReviewsWithReviewer()
        {
            await AddAcceptedReservationAsync(_data.Hobbit, _data.Buyer);
            await _service.CreateAsync(_data.Seller.Id, _data.Buyer.Id, 4, null);

            var result = await _service.GetForSellerAsync(_data.Seller.Id);

            Assert.That(result.Single().Reviewer.Email, Is.EqualTo("buyer@test.bg"));
        }

        [Test]
        public async Task GetAverageRatingAsync_NoReviews_ReturnsNull()
        {
            Assert.That(await _service.GetAverageRatingAsync(_data.Seller.Id), Is.Null);
        }

        [Test]
        public async Task GetAverageRatingAsync_TwoReviews_ReturnsAverage()
        {
            await AddAcceptedReservationAsync(_data.Hobbit, _data.Buyer);
            await AddAcceptedReservationAsync(_data.Cosmos, _data.Other);
            await _service.CreateAsync(_data.Seller.Id, _data.Buyer.Id, 5, null);
            await _service.CreateAsync(_data.Seller.Id, _data.Other.Id, 4, null);

            Assert.That(await _service.GetAverageRatingAsync(_data.Seller.Id), Is.EqualTo(4.5));
        }

        [Test]
        public async Task DeleteAsync_ByAuthor_RemovesReviewAndReturnsSellerId()
        {
            await AddAcceptedReservationAsync(_data.Hobbit, _data.Buyer);
            await _service.CreateAsync(_data.Seller.Id, _data.Buyer.Id, 5, null);
            var reviewId = _context.Reviews.Single().Id;

            var sellerId = await _service.DeleteAsync(reviewId, _data.Buyer.Id, isAdmin: false);

            Assert.That(sellerId, Is.EqualTo(_data.Seller.Id));
            Assert.That(_context.Reviews, Is.Empty);
        }

        [Test]
        public async Task DeleteAsync_ByAdmin_RemovesReview()
        {
            await AddAcceptedReservationAsync(_data.Hobbit, _data.Buyer);
            await _service.CreateAsync(_data.Seller.Id, _data.Buyer.Id, 1, null);
            var reviewId = _context.Reviews.Single().Id;

            await _service.DeleteAsync(reviewId, _data.Other.Id, isAdmin: true);

            Assert.That(_context.Reviews, Is.Empty);
        }

        [Test]
        public async Task DeleteAsync_ByOtherUser_ThrowsUnauthorizedAccessException()
        {
            await AddAcceptedReservationAsync(_data.Hobbit, _data.Buyer);
            await _service.CreateAsync(_data.Seller.Id, _data.Buyer.Id, 5, null);
            var reviewId = _context.Reviews.Single().Id;

            Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _service.DeleteAsync(reviewId, _data.Other.Id, isAdmin: false));
        }

        [Test]
        public void DeleteAsync_MissingReview_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(
                () => _service.DeleteAsync(9999, _data.Buyer.Id, isAdmin: true));
        }
    }
}
