using Microsoft.AspNetCore.Hosting;

namespace EcoTracker.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FileService> _logger;

        public long MaxFileSize => 10 * 1024 * 1024; // 10MB

        private readonly Dictionary<string, string[]> _allowedExtensions = new()
        {
            ["images"] = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" },
            ["documents"] = new[] { ".pdf", ".doc", ".docx", ".txt" },
            ["receipts"] = new[] { ".jpg", ".jpeg", ".png", ".pdf" }
        };

        public FileService(IWebHostEnvironment environment, ILogger<FileService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string?> SaveFileAsync(IFormFile file, string folder, string? customFileName = null)
        {
            if (file == null || file.Length == 0)
                return null;

            if (file.Length > MaxFileSize)
                throw new InvalidOperationException($"File size exceeds maximum allowed size of {MaxFileSize / 1024 / 1024}MB");

            ValidateFileExtension(file, folder);

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folder);
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = customFileName ?? $"{Guid.NewGuid()}_{SanitizeFileName(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            _logger.LogInformation("File saved: {FilePath}", filePath);
            return $"/uploads/{folder}/{fileName}";
        }

        public async Task<List<string>> SaveFilesAsync(List<IFormFile> files, string folder)
        {
            var filePaths = new List<string>();

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    var filePath = await SaveFileAsync(file, folder);
                    if (!string.IsNullOrEmpty(filePath))
                        filePaths.Add(filePath);
                }
            }

            return filePaths;
        }

        public Task DeleteFileAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return Task.CompletedTask;

            try
            {
                var fullPath = Path.Combine(_environment.WebRootPath, filePath.TrimStart('/'));

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    _logger.LogInformation("File deleted: {FilePath}", fullPath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file {FilePath}", filePath);
                throw;
            }

            return Task.CompletedTask;
        }


        public bool IsValidImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return _allowedExtensions["images"].Contains(extension);
        }

        public bool IsValidDocument(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return _allowedExtensions["documents"].Contains(extension);
        }

        private void ValidateFileExtension(IFormFile file, string folder)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (_allowedExtensions.ContainsKey(folder))
            {
                if (!_allowedExtensions[folder].Contains(extension))
                    throw new InvalidOperationException($"Invalid file extension for {folder}. Allowed: {string.Join(", ", _allowedExtensions[folder])}");
            }
        }

        private string SanitizeFileName(string fileName)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = new string(fileName
                .Where(ch => !invalidChars.Contains(ch))
                .ToArray());

            return sanitized.Length > 100 ? sanitized.Substring(0, 100) : sanitized;
        }
    }
}