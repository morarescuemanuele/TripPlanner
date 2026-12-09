using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TripPlanner.Models
{
    public enum ActivityMediaType
    {
        Image,
        UploadedVideo,
        Embed
    }
    public class ActivityMedia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ActivityId { get; set; }

        [ForeignKey("ActivityId")]
        public virtual Activity? Activity { get; set; }

        public ActivityMediaType Type { get; set; }

        public string? FilePath { get; set; }

        public string? EmbedUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
