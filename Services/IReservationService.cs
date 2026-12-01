using BookSwap.Models;

using BookSwap.Models;

namespace BookSwap.Services
{
    public interface IReservationService
    {
        Task CreateAsync(int bookId, string buyerId, string? message);

        Task<IEnumerable<Reservation>> GetByBuyerAsync(string buyerId);

        Task<IEnumerable<Reservation>> GetForSellerAsync(string sellerId);

        Task AcceptAsync(int reservationId, string sellerId);

        Task RejectAsync(int reservationId, string sellerId);

        Task CancelAsync(int reservationId, string buyerId);
    }
}
