namespace TripPlanner.Services
{
    public interface ITripAccessService
    {
        Task<bool> IsOrganizerAsync(int tripId, string? userId);
        Task<bool> IsParticipantAsync(int tripId, string? userId);
        Task<bool> IsTripMemberAsync(int tripId, string? userId);
        Task<bool> CanManageTripAsync(int tripId, string? userId, bool isAdmin);
    }
}
