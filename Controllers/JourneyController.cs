using Microsoft.AspNetCore.Mvc;
using PhumelelePortfolio.Repositories;
using PhumelelePortfolio.ViewModels;

namespace PhumelelePortfolio.Controllers
{
    public class JourneyController : Controller
    {
        private readonly IJourneyRepository _journeyRepo;

        public JourneyController(IJourneyRepository journeyRepo)
        {
            _journeyRepo = journeyRepo;
        }

        // GET /Journey  — Full timeline
        public async Task<IActionResult> Index(string? category)
        {
            var all = await _journeyRepo.GetAllAsync();

            var categories = all.Select(e => e.Category).Distinct().OrderBy(c => c).ToList();

            var filtered = string.IsNullOrEmpty(category)
                ? all
                : all.Where(e => e.Category == category);

            var vm = new TimelineViewModel
            {
                Events = filtered,
                FilterCategory = category,
                Categories = categories
            };

            return View(vm);
        }

        // GET /Journey/Detail/5  — Single event detail
        public async Task<IActionResult> Detail(int id)
        {
            var ev = await _journeyRepo.GetByIdAsync(id);
            if (ev == null) return NotFound();

            var all = await _journeyRepo.GetAllAsync();
            var related = all
                .Where(e => e.Id != id && e.Category == ev.Category)
                .Take(3)
                .ToList();

            var vm = new JourneyDetailViewModel
            {
                Event = ev,
                RelatedEvents = related
            };

            return View(vm);
        }
    }
}
