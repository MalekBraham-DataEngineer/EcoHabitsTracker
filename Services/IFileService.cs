namespace EcoTracker.Services
{
    public interface IFileService
    {
        Task<string?> SaveFileAsync(IFormFile file, string folder, string? customFileName = null);
        Task DeleteFileAsync(string filePath);
        Task<List<string>> SaveFilesAsync(List<IFormFile> files, string folder);
        bool IsValidImage(IFormFile file);
        bool IsValidDocument(IFormFile file);
        long MaxFileSize { get; }
    }
}