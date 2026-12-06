namespace TripPlanner.Services
{
    public class LocalMediaStorageService : IMediaStorageService
    {
        static readonly HashSet<string> imageExt = [".jpg", ".jpeg", ".png", ".webp"];
        static readonly HashSet<string> videoExt = [".mp4", ".webm"];
        const int maxImageBytes = 5 * 1024 * 1024;
        const int maxVideoBytes = 25 * 1024 * 1024;

        private readonly IWebHostEnvironment _env;

        public LocalMediaStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void Delete(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return;
            }

            string fullPath = relativePath.Trim('/').Replace('/', Path.DirectorySeparatorChar);
            fullPath = Path.GetFullPath(Path.Combine(_env.WebRootPath, fullPath));
            string folder = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads")) + Path.DirectorySeparatorChar;

            if (!(fullPath.StartsWith(folder)))
            {
                return;
            }
            
            if(File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        public async Task<string> SaveAsync(IFormFile file, int tripId)
        {
            string folder = Path.Combine(_env.WebRootPath, "uploads", tripId.ToString());
            Directory.CreateDirectory(folder);

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            string filename = $"{Guid.NewGuid()}{extension}";

            string fullPath = Path.Combine(folder, filename);
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{tripId}/{filename}";
        }

        public string? Validate(IFormFile file, MediaFileKind kind)
        {
            if (file is null || file.Length == 0)
            {
                return "Fisierul este gol.";
            }

            HashSet<string> allowed;
            long maxBytes;
            if (kind == MediaFileKind.Image) 
            {
                allowed = imageExt;
                maxBytes = maxImageBytes;
            }
            else
            {
                allowed = videoExt;
                maxBytes = maxVideoBytes;
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!(allowed.Contains(extension)))
            {
                return $"Formate acceptate: {string.Join(", ", allowed)}.";
            }

            if (file.Length > maxBytes)
            {
                return $"Dimensiunea maxima a fisierului: {maxBytes / (1024 * 1024)}MB.";
            }

            return null;
        }
    }
}
