using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Matric2You.Models
{
    [Table("Videos")]
    public class Videos
    {
        public int LessonId { get; set; }

        public int VideoId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty; // Keep for URL videos
        public string? Description { get; set; }

        // NEW: Add these for embedded videos
        public byte[]? VideoData { get; set; }  // Store actual video bytes
        public string? ContentType { get; set; } // e.g., "video/mp4"
        public long FileSize { get; set; }       // Size in bytes

        // Navigation property (if you already had this)
        public Lesson? Lesson { get; set; }
    }
}
