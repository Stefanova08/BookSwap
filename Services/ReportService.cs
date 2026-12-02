using BookSwap.Data;
using BookSwap.Models;
using Microsoft.EntityFrameworkCore;

namespace BookSwap.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(int bookId, string reporterId, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new InvalidOperationException("Please describe the problem.");
            }

            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId)
                ?? throw new ArgumentException($"Book with id {bookId} does not exist.", nameof(bookId));

            if (book.SellerId == reporterId)
            {
                throw new InvalidOperationException("You cannot report your own listing.");
            }

            var alreadyReported = await _context.Reports
                .AnyAsync(r => r.BookId == bookId && r.ReporterId == reporterId && !r.IsResolved);

            if (alreadyReported)
            {
                throw new InvalidOperationException("You have already reported this listing. An administrator will review it soon.");
            }

            _context.Reports.Add(new Report
            {
                BookId = bookId,
                ReporterId = reporterId,
                Reason = reason.Trim(),
                IsResolved = false,
                CreatedOn = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Report>> GetAllAsync(bool onlyUnresolved)
        {
            var query = _context.Reports
                .Include(r => r.Book)
                 .ThenInclude(b => b.Seller)
                .Include(r => r.Reporter)
                .AsQueryable();

            if (onlyUnresolved)
            {
                query = query.Where(r => !r.IsResolved);
            }

            return await query
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task ResolveAsync(int reportId)
        {
            var report = await _context.Reports.FindAsync(reportId)
                ?? throw new ArgumentException($"Report with id {reportId} does not exist.", nameof(reportId));

            report.IsResolved = true;
            await _context.SaveChangesAsync();
        }
    }
}
