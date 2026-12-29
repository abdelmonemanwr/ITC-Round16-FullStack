using Microsoft.Extensions.ObjectPool;

namespace ELearning_Management_System.Helpers
{
    public static class Constants
    {
        public static readonly string[] AllowedFileExtensions = { ".jpg", ".jpeg", ".png" };
        
        public const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        
        public const long MultipartBodyLengthLimit = 6 * 1024 * 1024; // 5 MB

        public const string UploadsFolder = "uploads";

        //public const string[] Roles = {}
    }
}
