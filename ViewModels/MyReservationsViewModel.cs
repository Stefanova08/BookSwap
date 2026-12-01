using BookSwap.Models;

namespace BookSwap.ViewModels
{
    public class MyReservationsViewModel
    {
        public IEnumerable<Reservation> AsBuyer { get; set; } = new List<Reservation>();

        public IEnumerable<Reservation> AsSeller { get; set; } = new List<Reservation>();
    }
}
