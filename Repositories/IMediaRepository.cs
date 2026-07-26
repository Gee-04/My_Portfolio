using PhumelelePortfolio.Models;

namespace PhumelelePortfolio.Repositories
{
    public interface IMediaRepository
    {
        Task<IEnumerable<MediaItem>> GetByEventIdAsync(int eventId);
        Task<MediaItem> CreateAsync(MediaItem mediaItem);
        Task DeleteAsync(int id);
        Task SetHeroAsync(int mediaId, int eventId);
    }
}
