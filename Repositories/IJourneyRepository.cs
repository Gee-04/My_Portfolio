using PhumelelePortfolio.Models;

namespace PhumelelePortfolio.Repositories
{
    public interface IJourneyRepository
    {
        Task<IEnumerable<JourneyEvent>> GetAllAsync();
        Task<IEnumerable<JourneyEvent>> GetFeaturedAsync();
        Task<JourneyEvent?> GetByIdAsync(int id);
        Task<JourneyEvent> CreateAsync(JourneyEvent journeyEvent);
        Task<JourneyEvent> UpdateAsync(JourneyEvent journeyEvent);
        Task DeleteAsync(int id);
    }
}
