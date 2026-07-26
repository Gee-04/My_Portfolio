using Microsoft.EntityFrameworkCore;
using PhumelelePortfolio.Data;
using PhumelelePortfolio.Models;

namespace PhumelelePortfolio.Repositories
{
    public class MediaRepository : IMediaRepository
    {
        private readonly PortfolioDbContext _context;

        public MediaRepository(PortfolioDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MediaItem>> GetByEventIdAsync(int eventId)
        {
            return await _context.MediaItems
                .Where(m => m.JourneyEventId == eventId)
                .OrderBy(m => m.SortOrder)
                .ToListAsync();
        }

        public async Task<MediaItem> CreateAsync(MediaItem mediaItem)
        {
            mediaItem.UploadedAt = DateTime.UtcNow;
            _context.MediaItems.Add(mediaItem);
            await _context.SaveChangesAsync();
            return mediaItem;
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _context.MediaItems.FindAsync(id);
            if (item != null)
            {
                _context.MediaItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task SetHeroAsync(int mediaId, int eventId)
        {
            // Clear existing hero for this event
            var existing = await _context.MediaItems
                .Where(m => m.JourneyEventId == eventId && m.IsHero)
                .ToListAsync();

            foreach (var m in existing)
                m.IsHero = false;

            // Set new hero
            var newHero = await _context.MediaItems.FindAsync(mediaId);
            if (newHero != null)
                newHero.IsHero = true;

            await _context.SaveChangesAsync();
        }
    }
}
