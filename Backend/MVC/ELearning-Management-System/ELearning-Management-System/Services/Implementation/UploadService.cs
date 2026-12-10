using ELearning_Management_System.Helpers;
using ELearning_Management_System.Services.Abstraction;

namespace ELearning_Management_System.Services.Implementation
{
    public class UploadService : IUploadService
    {
        private readonly IWebHostEnvironment _environment;

        public UploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            // 1. Validate file extension
            if (file.Length > Constants.MaxFileSize)
            {
                throw new ArgumentException($"File size exceeds the maximum limit of {Constants.MaxFileSize} bytes.");
            }

            if (file.Length == 0)
            {
                throw new ArgumentException("The selected file is empty.");
            }

            // 2. Validate file extension
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!Constants.AllowedFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"Invalid file extension. Allowed extensions are: {string.Join(", ", Constants.AllowedFileExtensions)}");
            }

            // 3. Validate actual file signature
            var isValid = await IsValidImageAsync(file, fileExtension);
            if (!isValid)
            {
                throw new ArgumentException($"Invalid file format");
            }

            // 4. Generate unique filename
            var fileName = $"{Guid.NewGuid():N}{fileExtension}";

            // 5. Get uploads folder
            var uploadsFolder = Path.Combine(_environment.WebRootPath, Constants.UploadsFolder);
            Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, fileName);

            // 6. Save file
            try
            {
                await using var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);

                await file.CopyToAsync(stream);
            }
            catch
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                throw;
            }

            return $"/{Constants.UploadsFolder}/{fileName}";
        }

        private async Task<bool> IsValidImageAsync(IFormFile file, string extension)
        {
            var header = new byte[12];

            await using var stream = file.OpenReadStream();

            var bytesRead = await stream.ReadAsync(header.AsMemory());

            var signature = header.AsSpan(0, bytesRead);

            return extension.ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" =>
                    signature.Length >= 3 &&
                    signature[0] == 0xFF &&
                    signature[1] == 0xD8 &&
                    signature[2] == 0xFF,

                ".png" =>
                    signature.Length >= 8 &&
                    signature[..8].SequenceEqual(new byte[]
                    {
                        0x89, 0x50, 0x4E, 0x47,
                        0x0D, 0x0A, 0x1A, 0x0A
                    }),

                _ => false
            };
        }
    }
}
