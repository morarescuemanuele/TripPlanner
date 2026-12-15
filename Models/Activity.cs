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

    public class Activity : IValidatableObject
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TripId { get; set; }

        [ForeignKey("TripId")]
        public virtual Trip? Trip { get; set; }

        [Required(ErrorMessage = "Titlul este obligatoriu")]
        [Display(Name = "Titlu")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea este obligatorie")]
        [Display(Name = "Descriere")]
        public string Description { get; set; } = string.Empty;

        public ActivityStatus Status { get; set; } = ActivityStatus.DeFacut;

        [Required(ErrorMessage = "Data de început este obligatorie")]
        [Display(Name = "Data de început")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Data de sfârșit este obligatorie")]
        [Display(Name = "Data de sfârșit")]
        public DateTime EndDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<ActivityMedia>? Media { get; set; }

        public virtual ICollection<ActivityAssignment>? Assignments { get; set; }
    
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate <= StartDate)
            {
                yield return new ValidationResult("Data de sfârșit trebuie să fie după data de început.", 
                    new[] { nameof(EndDate) });
            }
        }
    }
}