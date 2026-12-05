namespace TripPlanner.Services
{
    public interface IMediaStorageService
    {
        string? Validate(IFormFile file, MediaFileKind kind);

        Task<string> SaveAsync(IFormFile file, int tripId);

        void Delete(string? relativePath);
    }
}
