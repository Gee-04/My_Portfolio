using System.ComponentModel.DataAnnotations;

namespace PhumelelePortfolio.Models
{
    public class MediaItem
    {
        public int Id { get; set; }

        public int JourneyEventId { get; set; }

        [Required, MaxLength(300)]
        public string FileName { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string MediaType { get; set; } = string.Empty; // "image" or "video"

        [MaxLength(200)]
        public string? Caption { get; set; }

        public bool IsHero { get; set; } = false; // Hero image shown on timeline card

        public int SortOrder { get; set; } = 0;

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public JourneyEvent? JourneyEvent { get; set; }

        // Helper property — not mapped
        public string FilePath => $"/uploads/{(MediaType == "video" ? "videos" : "images")}/{FileName}";
    }
}
