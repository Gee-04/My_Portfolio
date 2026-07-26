using Microsoft.EntityFrameworkCore;
using PhumelelePortfolio.Data;
using PhumelelePortfolio.Models;

namespace PhumelelePortfolio.Repositories
{
    public class JourneyRepository : IJourneyRepository
    {
        private readonly PortfolioDbContext _context;

        public JourneyRepository(PortfolioDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<JourneyEvent>> GetAllAsync()
        {
            return await _context.JourneyEvents
                .Include(j => j.MediaItems)
                .OrderBy(j => j.SortOrder)
                .ThenBy(j => j.EventDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<JourneyEvent>> GetFeaturedAsync()
        {
            return await _context.JourneyEvents
                .Include(j => j.MediaItems)
                .Where(j => j.IsFeatured)
                .OrderBy(j => j.SortOrder)
                .ToListAsync();
        }

        public async Task<JourneyEvent?> GetByIdAsync(int id)
        {
            return await _context.JourneyEvents
                .Include(j => j.MediaItems.OrderBy(m => m.SortOrder))
                .FirstOrDefaultAsync(j => j.Id == id);
        }

        public async Task<JourneyEvent> CreateAsync(JourneyEvent journeyEvent)
        {
            journeyEvent.CreatedAt = DateTime.UtcNow;
            _context.JourneyEvents.Add(journeyEvent);
            await _context.SaveChangesAsync();
            return journeyEvent;
        }

        public async Task<JourneyEvent> UpdateAsync(JourneyEvent journeyEvent)
        {
            _context.JourneyEvents.Update(journeyEvent);
            await _context.SaveChangesAsync();
            return journeyEvent;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.JourneyEvents.FindAsync(id);
            if (entity != null)
            {
                _context.JourneyEvents.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
