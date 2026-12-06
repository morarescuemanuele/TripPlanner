using System.ComponentModel.DataAnnotations.Schema;

namespace TripPlanner.Models
{
    public class TripParticipant
    {
        public int TripId { get; set; }

        [ForeignKey("TripId")]
        public virtual Trip? Trip { get; set; }

        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.Now;
    }
}