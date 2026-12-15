using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;

namespace TripPlanner.Services
{
    public class TripAccessService : ITripAccessService
    {
        private readonly ApplicationDbContext _db;

        public TripAccessService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<bool> IsOrganizerAsync(int tripId, string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            return await _db.Trips
                .AnyAsync(t => t.Id == tripId && t.OrganizerId == userId);
        }

        public async Task<bool> IsParticipantAsync(int tripId, string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            return await _db.TripParticipants
                .AnyAsync(tp => tp.TripId == tripId && tp.UserId == userId);
        }

        public async Task<bool> IsTripMemberAsync(int tripId, string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            return await IsOrganizerAsync(tripId, userId)
                || await IsParticipantAsync(tripId, userId);
        }

        public async Task<bool> CanManageTripAsync(int tripId, string? userId, bool isAdmin)
        {
            if (isAdmin)
            {
                return true;
            }

            return await IsOrganizerAsync(tripId, userId);
        }
    }
}