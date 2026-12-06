using BookSwap.Data;
using BookSwap.Models;
using BookSwap.Services;
using NUnit.Framework;

namespace BookSwap.Tests
{
    [TestFixture]
    public class ReservationServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ReservationService _service = null!;
        private TestData _data = null!;

        [SetUp]
        public async Task SetUp()
        {
            _context = TestDb.CreateContext();
            _data = await TestDb.SeedAsync(_context);
            _service = new ReservationService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private async Task<Reservation> CreatePendingReservationAsync()
        {
            await _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "I can pick it up tomorrow.");
            return _context.Reservations.Single();
        }

        [Test]
        public async Task CreateAsync_ValidRequest_CreatesPendingReservationAndReservesBook()
        {
            var reservation = await CreatePendingReservationAsync();

            Assert.That(reservation.Status, Is.EqualTo(ReservationStatus.Pending));
            Assert.That(reservation.BuyerId, Is.EqualTo(_data.Buyer.Id));
            Assert.That(reservation.Message, Is.EqualTo("I can pick it up tomorrow."));
            Assert.That(_data.Hobbit.Status, Is.EqualTo(BookStatus.Reserved));
        }

        [Test]
        public async Task CreateAsync_EmptyMessage_SavesNullMessage()
        {
            await _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "   ");

            Assert.That(_context.Reservations.Single().Message, Is.Null);
        }

        [Test]
        public void CreateAsync_OwnBook_ThrowsInvalidOperationException()
        {
            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(_data.Hobbit.Id, _data.Seller.Id, null));
        }

        [Test]
        public void CreateAsync_BookNotAvailable_ThrowsInvalidOperationException()
        {
            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(_data.Dune.Id, _data.Buyer.Id, null));
        }

        [Test]
        public void CreateAsync_MissingBook_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(9999, _data.Buyer.Id, null));
        }

        [Test]
        public async Task GetByBuyerAsync_ReturnsOnlyReservationsOfThatBuyer()
        {
            await CreatePendingReservationAsync();

            var buyerReservations = await _service.GetByBuyerAsync(_data.Buyer.Id);
            var otherReservations = await _service.GetByBuyerAsync(_data.Other.Id);

            Assert.That(buyerReservations.Single().Book.Title, Is.EqualTo("The Hobbit"));
            Assert.That(otherReservations, Is.Empty);
        }

        [Test]
        public async Task GetForSellerAsync_ReturnsReservationsForSellersBooks()
        {
            await CreatePendingReservationAsync();

            var result = await _service.GetForSellerAsync(_data.Seller.Id);

            Assert.That(result.Single().Buyer.Email, Is.EqualTo("buyer@test.bg"));
        }

        [Test]
        public async Task AcceptAsync_ByOwner_AcceptsReservationAndMarksBookSold()
        {
            var reservation = await CreatePendingReservationAsync();

            await _service.AcceptAsync(reservation.Id, _data.Seller.Id);

            Assert.That(reservation.Status, Is.EqualTo(ReservationStatus.Accepted));
            Assert.That(_data.Hobbit.Status, Is.EqualTo(BookStatus.Sold));
        }

        [Test]
        public async Task AcceptAsync_NotOwner_ThrowsUnauthorizedAccessException()
        {
            var reservation = await CreatePendingReservationAsync();

            Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _service.AcceptAsync(reservation.Id, _data.Other.Id));
        }

        [Test]
        public async Task AcceptAsync_AlreadyProcessed_ThrowsInvalidOperationException()
        {
            var reservation = await CreatePendingReservationAsync();
            await _service.RejectAsync(reservation.Id, _data.Seller.Id);

            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.AcceptAsync(reservation.Id, _data.Seller.Id));
        }

        [Test]
        public void AcceptAsync_MissingReservation_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(
                () => _service.AcceptAsync(9999, _data.Seller.Id));
        }

        [Test]
        public async Task RejectAsync_ByOwner_RejectsReservationAndMakesBookAvailable()
        {
            var reservation = await CreatePendingReservationAsync();

            await _service.RejectAsync(reservation.Id, _data.Seller.Id);

            Assert.That(reservation.Status, Is.EqualTo(ReservationStatus.Rejected));
            Assert.That(_data.Hobbit.Status, Is.EqualTo(BookStatus.Available));
        }

        [Test]
        public async Task CancelAsync_ByBuyer_CancelsReservationAndMakesBookAvailable()
        {
            var reservation = await CreatePendingReservationAsync();

            await _service.CancelAsync(reservation.Id, _data.Buyer.Id);

            Assert.That(reservation.Status, Is.EqualTo(ReservationStatus.Cancelled));
            Assert.That(_data.Hobbit.Status, Is.EqualTo(BookStatus.Available));
        }

        [Test]
        public async Task CancelAsync_NotBuyer_ThrowsUnauthorizedAccessException()
        {
            var reservation = await CreatePendingReservationAsync();

            Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _service.CancelAsync(reservation.Id, _data.Other.Id));
        }
    }
}
