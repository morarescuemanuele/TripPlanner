using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Models;

namespace TripPlanner.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Trip> Trips { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<TripParticipant> TripParticipants { get; set; }
        public DbSet<ActivityMedia> ActivityMedia { get; set; }
        public DbSet<ActivityAssignment> ActivityAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<TripParticipant>()
                .HasKey(tp => new { tp.TripId, tp.UserId });

            modelBuilder.Entity<ActivityAssignment>()
                .HasKey(aa => new { aa.ActivityId, aa.UserId });

            modelBuilder.Entity<TripParticipant>()
                .HasOne(tp => tp.User)
                .WithMany()
                .HasForeignKey(tp => tp.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActivityAssignment>()
                .HasOne(aa => aa.User)
                .WithMany()
                .HasForeignKey(aa => aa.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}