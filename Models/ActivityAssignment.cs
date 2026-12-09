using System.ComponentModel.DataAnnotations.Schema;

namespace TripPlanner.Models
{
    public class ActivityAssignment
    {
        public int ActivityId { get; set; }

        [ForeignKey("ActivityId")]
        public virtual Activity? Activity { get; set; }

        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.Now;

    }
}
