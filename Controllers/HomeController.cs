using Microsoft.AspNetCore.Mvc;
using PhumelelePortfolio.Repositories;
using PhumelelePortfolio.ViewModels;

namespace PhumelelePortfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly IJourneyRepository _journeyRepo;

        public HomeController(IJourneyRepository journeyRepo)
        {
            _journeyRepo = journeyRepo;
        }

        public async Task<IActionResult> Index()
        {
            var featured = await _journeyRepo.GetFeaturedAsync();
            var vm = new TimelineViewModel
            {
                Events = featured
            };
            return View(vm);
        }

        public IActionResult Resume()
        {
            // Download resume PDF from wwwroot/resume/
            var resumePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resume", "Phumelela_Sesoana_CV.pdf");
            if (System.IO.File.Exists(resumePath))
            {
                var fileBytes = System.IO.File.ReadAllBytes(resumePath);
                return File(fileBytes, "application/pdf", "Phumelela_Sesoana_CV.pdf");
            }

            TempData["Message"] = "Resume PDF not yet uploaded. Add it to wwwroot/resume/Phumelela_Sesoana_CV.pdf";
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
