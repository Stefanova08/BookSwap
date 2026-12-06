using BookSwap.Data;
using BookSwap.Models;
using BookSwap.Services;
using NUnit.Framework;

namespace BookSwap.Tests
{
    [TestFixture]
    public class StatisticsServiceTests
    {
        private ApplicationDbContext _context = null!;
        private StatisticsService _service = null!;
        private TestData _data = null!;

        [SetUp]
        public async Task SetUp()
        {
            _context = TestDb.CreateContext();
            _data = await TestDb.SeedAsync(_context);
            _service = new StatisticsService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetDashboardAsync_ReturnsCorrectCounts()
        {
            _context.Reservations.Add(new Reservation
            {
                BookId = _data.Hobbit.Id,
                BuyerId = _data.Buyer.Id,
                Status = ReservationStatus.Pending,
                CreatedOn = DateTime.Now
            });
            _context.Reports.Add(new Report
            {
                BookId = _data.Cosmos.Id,
                ReporterId = _data.Buyer.Id,
                Reason = "Fake listing",
                IsResolved = false,
                CreatedOn = DateTime.Now
            });
            await _context.SaveChangesAsync();

            var result = await _service.GetDashboardAsync();

            Assert.That(result.TotalBooks, Is.EqualTo(3));
            Assert.That(result.AvailableBooks, Is.EqualTo(2));
            Assert.That(result.TotalUsers, Is.EqualTo(3));
            Assert.That(result.PendingReservations, Is.EqualTo(1));
            Assert.That(result.OpenReports, Is.EqualTo(1));
        }
    }
}
