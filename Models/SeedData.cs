using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;

namespace TripPlanner.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                if (context.Roles.Any())
                {
                    return;
                }

                // 1. Crearea rolurilor în AspNetRoles
                context.Roles.AddRange(
                    new IdentityRole
                    {
                        Id = "2c5e174e-3b0e-446f-86af-483d56fd7210",
                        Name = "Admin",
                        NormalizedName = "Admin".ToUpper()
                    },
                    new IdentityRole
                    {
                        Id = "2c5e174e-3b0e-446f-86af-483d56fd7211",
                        Name = "Member",
                        NormalizedName = "Member".ToUpper()
                    }
                );

                var hasher = new PasswordHasher<ApplicationUser>();

                // 2. Crearea utilizatorilor în AspNetUsers
                context.Users.AddRange(
                    new ApplicationUser
                    {
                        Id = "8e445865-a24d-4543-a6c6-9443d048cdb0",
                        UserName = "admin@tripplanner.ro",
                        EmailConfirmed = true,
                        NormalizedEmail = "ADMIN@TRIPPLANNER.RO",
                        Email = "admin@tripplanner.ro",
                        NormalizedUserName = "ADMIN@TRIPPLANNER.RO",
                        FirstName = "Admin",
                        LastName = "Sistem",
                        PasswordHash = hasher.HashPassword(null!, "Admin1!")
                    },
                    new ApplicationUser
                    {
                        Id = "8e445865-a24d-4543-a6c6-9443d048cdb1",
                        UserName = "alex@tripplanner.ro",
                        EmailConfirmed = true,
                        NormalizedEmail = "ALEX@TRIPPLANNER.RO",
                        Email = "alex@tripplanner.ro",
                        NormalizedUserName = "ALEX@TRIPPLANNER.RO",
                        FirstName = "Alex",
                        LastName = "Popescu",
                        PasswordHash = hasher.HashPassword(null!, "Member1!")
                    },
                    new ApplicationUser
                    {
                        Id = "8e445865-a24d-4543-a6c6-9443d048cdb2",
                        UserName = "maria@tripplanner.ro",
                        EmailConfirmed = true,
                        NormalizedEmail = "MARIA@TRIPPLANNER.RO",
                        Email = "maria@tripplanner.ro",
                        NormalizedUserName = "MARIA@TRIPPLANNER.RO",
                        FirstName = "Maria",
                        LastName = "Ionescu",
                        PasswordHash = hasher.HashPassword(null!, "Member1!")
                    }
                );

                // 3. Asocierea utilizatorilor cu rolurile în AspNetUserRoles
                context.UserRoles.AddRange(
                    new IdentityUserRole<string>
                    {
                        RoleId = "2c5e174e-3b0e-446f-86af-483d56fd7210",
                        UserId = "8e445865-a24d-4543-a6c6-9443d048cdb0"
                    },
                    new IdentityUserRole<string>
                    {
                        RoleId = "2c5e174e-3b0e-446f-86af-483d56fd7211",
                        UserId = "8e445865-a24d-4543-a6c6-9443d048cdb1"
                    },
                    new IdentityUserRole<string>
                    {
                        RoleId = "2c5e174e-3b0e-446f-86af-483d56fd7211",
                        UserId = "8e445865-a24d-4543-a6c6-9443d048cdb2"
                    }
                );

                context.SaveChanges();
            }
        }
    }
}