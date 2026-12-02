using BookSwap.Data;
using BookSwap.Models;
using BookSwap.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BookSwap.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly ApplicationDbContext _context;

        public StatisticsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            return new DashboardViewModel
            {
                TotalBooks = await _context.Books.CountAsync(),
                AvailableBooks = await _context.Books.CountAsync(b => b.Status == BookStatus.Available),
                TotalUsers = await _context.Users.CountAsync(),
                PendingReservations = await _context.Reservations.CountAsync(r => r.Status == ReservationStatus.Pending),
                OpenReports = await _context.Reports.CountAsync(r => !r.IsResolved)
            };
        }
    }
}