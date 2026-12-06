using BookSwap.Data;
using BookSwap.Services;
using NUnit.Framework;

namespace BookSwap.Tests
{
    [TestFixture]
    public class ReportServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ReportService _service = null!;
        private TestData _data = null!;

        [SetUp]
        public async Task SetUp()
        {
            _context = TestDb.CreateContext();
            _data = await TestDb.SeedAsync(_context);
            _service = new ReportService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task CreateAsync_ValidReport_SavesOpenReport()
        {
            await _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "  The price looks fake.  ");

            var report = _context.Reports.Single();
            Assert.That(report.Reason, Is.EqualTo("The price looks fake."));
            Assert.That(report.IsResolved, Is.False);
        }

        [Test]
        public void CreateAsync_EmptyReason_ThrowsInvalidOperationException()
        {
            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "   "));
        }

        [Test]
        public void CreateAsync_OwnListing_ThrowsInvalidOperationException()
        {
            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(_data.Hobbit.Id, _data.Seller.Id, "Reporting myself"));
        }

        [Test]
        public void CreateAsync_MissingBook_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(9999, _data.Buyer.Id, "Fake listing"));
        }

        [Test]
        public async Task CreateAsync_DuplicateOpenReport_ThrowsInvalidOperationException()
        {
            await _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "Fake listing");

            Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "Fake listing again"));
        }

        [Test]
        public async Task CreateAsync_AfterPreviousReportResolved_AllowsNewReport()
        {
            await _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "Fake listing");
            await _service.ResolveAsync(_context.Reports.Single().Id);

            await _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "Still looks fake");

            Assert.That(_context.Reports.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetAllAsync_OnlyUnresolved_ReturnsOpenReports()
        {
            await _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "Fake listing");
            await _service.CreateAsync(_data.Cosmos.Id, _data.Buyer.Id, "Wrong information");
            await _service.ResolveAsync(_context.Reports.First().Id);

            var result = await _service.GetAllAsync(onlyUnresolved: true);

            Assert.That(result.Count(), Is.EqualTo(1));
            Assert.That(result.All(r => !r.IsResolved), Is.True);
        }

        [Test]
        public async Task GetAllAsync_All_ReturnsResolvedAndOpenReports()
        {
            await _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "Fake listing");
            await _service.CreateAsync(_data.Cosmos.Id, _data.Buyer.Id, "Wrong information");
            await _service.ResolveAsync(_context.Reports.First().Id);

            var result = await _service.GetAllAsync(onlyUnresolved: false);

            Assert.That(result.Count(), Is.EqualTo(2));
            Assert.That(result.First().Reporter.Email, Is.EqualTo("buyer@test.bg"));
        }

        [Test]
        public async Task ResolveAsync_ExistingReport_MarksItResolved()
        {
            await _service.CreateAsync(_data.Hobbit.Id, _data.Buyer.Id, "Fake listing");
            var report = _context.Reports.Single();

            await _service.ResolveAsync(report.Id);

            Assert.That(report.IsResolved, Is.True);
        }

        [Test]
        public void ResolveAsync_MissingReport_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() => _service.ResolveAsync(9999));
        }
    }
}
