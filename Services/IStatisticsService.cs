using BookSwap.ViewModels;

namespace BookSwap.Services
{
    public interface IStatisticsService
    {
        Task<DashboardViewModel> GetDashboardAsync();
    }
}