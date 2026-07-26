using Microsoft.AspNetCore.Mvc;
using PhumelelePortfolio.Models;
using PhumelelePortfolio.Repositories;
using PhumelelePortfolio.ViewModels;

namespace PhumelelePortfolio.Controllers
{
    public class AdminController : Controller
    {
        private readonly IJourneyRepository _journeyRepo;
        private readonly IMediaRepository _mediaRepo;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public AdminController(
            IJourneyRepository journeyRepo,
            IMediaRepository mediaRepo,
            IConfiguration config,
            IWebHostEnvironment env)
        {
            _journeyRepo = journeyRepo;
            _mediaRepo = mediaRepo;
            _config = config;
            _env = env;
        }

        // ─── AUTH ────────────────────────────────────────────────────────────

        private bool IsAuthenticated => HttpContext.Session.GetString("AdminAuth") == "true";

        [HttpGet]
        public IActionResult Login() => IsAuthenticated ? RedirectToAction("Dashboard") : View(new AdminLoginViewModel());

        [HttpPost]
        public IActionResult Login(AdminLoginViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var correctPwd = _config["AdminSettings:Password"];
            if (vm.Password == correctPwd)
            {
                HttpContext.Session.SetString("AdminAuth", "true");
                return RedirectToAction("Dashboard");
            }

            ModelState.AddModelError("", "Incorrect password.");
            return View(vm);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ─── DASHBOARD ───────────────────────────────────────────────────────

        public async Task<IActionResult> Dashboard()
        {
            if (!IsAuthenticated) return RedirectToAction("Login");
            var events = await _journeyRepo.GetAllAsync();
            return View(events);
        }

        // ─── CREATE ──────────────────────────────────────────────────────────

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAuthenticated) return RedirectToAction("Login");
            return View(new JourneyEventFormViewModel { EventDate = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(JourneyEventFormViewModel vm)
        {
            if (!IsAuthenticated) return RedirectToAction("Login");
            if (!ModelState.IsValid) return View(vm);

            var ev = new JourneyEvent
            {
                Title = vm.Title,
                ShortDescription = vm.ShortDescription,
                FullDescription = vm.FullDescription,
                EventDate = vm.EventDate,
                Category = vm.Category,
                Location = vm.Location,
                IsFeatured = vm.IsFeatured,
                SortOrder = vm.SortOrder
            };

            var created = await _journeyRepo.CreateAsync(ev);

            // Handle optional media uploads with the form
            if (vm.MediaFiles != null && vm.MediaFiles.Count > 0)
                await SaveMediaFiles(vm.MediaFiles, created.Id);

            TempData["Success"] = "Journey event created successfully!";
            return RedirectToAction("Dashboard");
        }

        // ─── EDIT ────────────────────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuthenticated) return RedirectToAction("Login");
            var ev = await _journeyRepo.GetByIdAsync(id);
            if (ev == null) return NotFound();

            var vm = new JourneyEventFormViewModel
            {
                Id = ev.Id,
                Title = ev.Title,
                ShortDescription = ev.ShortDescription,
                FullDescription = ev.FullDescription,
                EventDate = ev.EventDate,
                Category = ev.Category,
                Location = ev.Location,
                IsFeatured = ev.IsFeatured,
                SortOrder = ev.SortOrder
            };
            ViewBag.ExistingMedia = ev.MediaItems;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(JourneyEventFormViewModel vm)
        {
            if (!IsAuthenticated) return RedirectToAction("Login");
            if (!ModelState.IsValid) return View(vm);

            var ev = await _journeyRepo.GetByIdAsync(vm.Id);
            if (ev == null) return NotFound();

            ev.Title = vm.Title;
            ev.ShortDescription = vm.ShortDescription;
            ev.FullDescription = vm.FullDescription;
            ev.EventDate = vm.EventDate;
            ev.Category = vm.Category;
            ev.Location = vm.Location;
            ev.IsFeatured = vm.IsFeatured;
            ev.SortOrder = vm.SortOrder;

            await _journeyRepo.UpdateAsync(ev);

            if (vm.MediaFiles != null && vm.MediaFiles.Count > 0)
                await SaveMediaFiles(vm.MediaFiles, ev.Id);

            TempData["Success"] = "Event updated!";
            return RedirectToAction("Dashboard");
        }

        // ─── DELETE ──────────────────────────────────────────────────────────

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuthenticated) return RedirectToAction("Login");
            await _journeyRepo.DeleteAsync(id);
            TempData["Success"] = "Event deleted.";
            return RedirectToAction("Dashboard");
        }

        // ─── MEDIA ───────────────────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> UploadMedia(int eventId)
        {
            if (!IsAuthenticated) return RedirectToAction("Login");
            var ev = await _journeyRepo.GetByIdAsync(eventId);
            if (ev == null) return NotFound();

            return View(new MediaUploadViewModel
            {
                JourneyEventId = eventId,
                EventTitle = ev.Title
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadMedia(MediaUploadViewModel vm)
        {
            if (!IsAuthenticated) return RedirectToAction("Login");
            if (!ModelState.IsValid) return View(vm);

            await SaveMediaFiles(vm.Files, vm.JourneyEventId, vm.Caption);

            TempData["Success"] = $"Uploaded {vm.Files.Count} file(s) successfully!";
            return RedirectToAction("Edit", new { id = vm.JourneyEventId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMedia(int id, int eventId)
        {
            if (!IsAuthenticated) return RedirectToAction("Login");
            await _mediaRepo.DeleteAsync(id);
            return RedirectToAction("Edit", new { id = eventId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetHero(int mediaId, int eventId)
        {
            if (!IsAuthenticated) return RedirectToAction("Login");
            await _mediaRepo.SetHeroAsync(mediaId, eventId);
            return RedirectToAction("Edit", new { id = eventId });
        }

        // ─── HELPERS ─────────────────────────────────────────────────────────

        private async Task SaveMediaFiles(List<IFormFile> files, int eventId, string? caption = null)
        {
            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                var isVideo = new[] { ".mp4", ".mov", ".avi", ".webm" }.Contains(ext);
                var isImage = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext);

                if (!isVideo && !isImage) continue;

                var folder = isVideo ? "videos" : "images";
                var uniqueName = $"{Guid.NewGuid()}{ext}";
                var savePath = Path.Combine(_env.WebRootPath, "uploads", folder, uniqueName);

                Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);

                using var stream = new FileStream(savePath, FileMode.Create);
                await file.CopyToAsync(stream);

                var media = new MediaItem
                {
                    JourneyEventId = eventId,
                    FileName = uniqueName,
                    MediaType = isVideo ? "video" : "image",
                    Caption = caption
                };

                await _mediaRepo.CreateAsync(media);
            }
        }
    }
}
