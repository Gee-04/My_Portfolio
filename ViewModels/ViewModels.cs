using System.ComponentModel.DataAnnotations;
using PhumelelePortfolio.Models;

namespace PhumelelePortfolio.ViewModels
{
    // Timeline overview page
    public class TimelineViewModel
    {
        public IEnumerable<JourneyEvent> Events { get; set; } = new List<JourneyEvent>();
        public string? FilterCategory { get; set; }
        public IEnumerable<string> Categories { get; set; } = new List<string>();
    }

    // Single event detail page
    public class JourneyDetailViewModel
    {
        public JourneyEvent Event { get; set; } = null!;
        public IEnumerable<JourneyEvent> RelatedEvents { get; set; } = new List<JourneyEvent>();
    }

    // Admin: create/edit event form
    public class JourneyEventFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Short description is required")]
        [MaxLength(500)]
        public string ShortDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full description is required")]
        public string FullDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event date is required")]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = string.Empty;

        public string? Location { get; set; }

        public bool IsFeatured { get; set; }

        public int SortOrder { get; set; }

        // For new media uploads alongside form
        public List<IFormFile>? MediaFiles { get; set; }
    }

    // Admin: media upload to existing event
    public class MediaUploadViewModel
    {
        [Required]
        public int JourneyEventId { get; set; }

        public string EventTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select at least one file")]
        public List<IFormFile> Files { get; set; } = new List<IFormFile>();

        public string? Caption { get; set; }
    }

    // Admin login
    public class AdminLoginViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
