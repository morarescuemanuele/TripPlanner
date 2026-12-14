using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TripPlanner.Models
{
    public class Trip
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Titlul este obligatoriu")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destinația este obligatorie")]
        public string Destination { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea este obligatorie")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Data de început este obligatorie")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Data de sfârșit este obligatorie")]
        public DateTime EndDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? OrganizerId { get; set; }

        [ForeignKey("OrganizerId")]
        public virtual ApplicationUser? Organizer { get; set; }

        public virtual ICollection<Activity>? Activities { get; set; }
        public virtual ICollection<TripParticipant>? Participants { get; set; }
        
    }
}