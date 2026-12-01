using BookSwap.Data;
using BookSwap.Models;
using Microsoft.EntityFrameworkCore;

namespace BookSwap.Services
{
    public class ReservationService : IReservationService
    {
        private readonly ApplicationDbContext _context;

        public ReservationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(int bookId, string buyerId, string? message)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId)
                ?? throw new ArgumentException($"Book with id {bookId} does not exist.", nameof(bookId));

            if (book.SellerId == buyerId)
            {
                throw new InvalidOperationException("You cannot reserve your own book.");
            }

            if (book.Status != BookStatus.Available)
            {
                throw new InvalidOperationException("This book is no longer available.");
            }

            _context.Reservations.Add(new Reservation
            {
                BookId = bookId,
                BuyerId = buyerId,
                Message = string.IsNullOrWhiteSpace(message) ? null : message.Trim(),
                Status = ReservationStatus.Pending,
                CreatedOn = DateTime.Now
            });

            book.Status = BookStatus.Reserved;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Reservation>> GetByBuyerAsync(string buyerId)
        {
            return await _context.Reservations
                .Where(r => r.BuyerId == buyerId)
                .Include(r => r.Book)
                    .ThenInclude(b => b.Seller)
                .Include(r => r.Book)
                    .ThenInclude(b => b.City)
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reservation>> GetForSellerAsync(string sellerId)
        {
            return await _context.Reservations
                .Where(r => r.Book.SellerId == sellerId)
                .Include(r => r.Book)
                .Include(r => r.Buyer)
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task AcceptAsync(int reservationId, string sellerId)
        {
            var reservation = await GetPendingForSellerAsync(reservationId, sellerId);

            reservation.Status = ReservationStatus.Accepted;
            reservation.Book.Status = BookStatus.Sold;

            await _context.SaveChangesAsync();
        }

        public async Task RejectAsync(int reservationId, string sellerId)
        {
            var reservation = await GetPendingForSellerAsync(reservationId, sellerId);

            reservation.Status = ReservationStatus.Rejected;
            reservation.Book.Status = BookStatus.Available;

            await _context.SaveChangesAsync();
        }

        public async Task CancelAsync(int reservationId, string buyerId)
        {
            var reservation = await GetWithBookAsync(reservationId);

            if (reservation.BuyerId != buyerId)
            {
                throw new UnauthorizedAccessException("You can only cancel your own reservations.");
            }

            EnsurePending(reservation);

            reservation.Status = ReservationStatus.Cancelled;
            reservation.Book.Status = BookStatus.Available;

            await _context.SaveChangesAsync();
        }

        private async Task<Reservation> GetPendingForSellerAsync(int reservationId, string sellerId)
        {
            var reservation = await GetWithBookAsync(reservationId);

            if (reservation.Book.SellerId != sellerId)
            {
                throw new UnauthorizedAccessException("You can only manage reservations for your own books.");
            }

            EnsurePending(reservation);
            return reservation;
        }

        private async Task<Reservation> GetWithBookAsync(int reservationId)
        {
            return await _context.Reservations
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r => r.Id == reservationId)
                ?? throw new ArgumentException($"Reservation with id {reservationId} does not exist.", nameof(reservationId));
        }

        private static void EnsurePending(Reservation reservation)
        {
            if (reservation.Status != ReservationStatus.Pending)
            {
                throw new InvalidOperationException("This reservation has already been processed.");
            }
        }
    }
}
