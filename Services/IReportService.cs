using BookSwap.Models;

namespace BookSwap.Services
{
    public interface IReportService
    {
        
        Task CreateAsync(int bookId, string reporterId, string reason);

        Task<IEnumerable<Report>> GetAllAsync(bool onlyUnresolved);

        Task ResolveAsync(int reportId);
    }
}
