using System.ComponentModel.DataAnnotations;

namespace PhumelelePortfolio.Models
{
    public class JourneyEvent
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string ShortDescription { get; set; } = string.Empty;

        [Required]
        public string FullDescription { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; }

        [MaxLength(100)]
        public string Category { get; set; } = string.Empty; // e.g. "Achievement", "Project", "Event"

        [MaxLength(100)]
        public string? Location { get; set; }

        public bool IsFeatured { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<MediaItem> MediaItems { get; set; } = new List<MediaItem>();
    }
}
