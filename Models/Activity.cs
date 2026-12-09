using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TripPlanner.Models
{
    public enum ActivityStatus
    {
        DeFacut = 0,
        InDesfasurare = 1,
        Finalizat = 2
    }

    public class Activity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TripId { get; set; }

        [ForeignKey("TripId")]
        public virtual Trip? Trip { get; set; }

        [Required(ErrorMessage = "Titlul este obligatoriu")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea este obligatorie")]
        public string Description { get; set; } = string.Empty;

        public ActivityStatus Status { get; set; } = ActivityStatus.DeFacut;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<ActivityMedia>? Media { get; set; }

        public virtual ICollection<ActivityAssignment>? Assignments { get; set; }
    }
}