using System.Text;

namespace ELearning_Management_System.Middlewares
{
    public class FileLoggerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _logFolderPath;
        private static readonly SemaphoreSlim _fileLock = new(1, 1);

        public FileLoggerMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            _logFolderPath = Path.Combine(env.ContentRootPath, "Logs");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if(!Directory.Exists(_logFolderPath))
            {
                Directory.CreateDirectory(_logFolderPath);
            }

            var logFilePath = Path.Combine(_logFolderPath, $"Request-{DateTime.UtcNow:yyyy-MM-dd}.txt");

            // Post /users/register
            var logRequestEntry = $"{DateTime.UtcNow:yyyy-MM-dd}: {context.Request.Method} {context.Request.Path} {Environment.NewLine}";

            await AppendLogSafelyAsync(logFilePath, logRequestEntry);

            await _next(context);
            var logResponseEntry = $"{DateTime.UtcNow:yyyy-MM-dd}: Response Status Code: {context.Response.StatusCode} {Environment.NewLine} --------------------------------------------------------------------------- {Environment.NewLine}";
            await AppendLogSafelyAsync(logFilePath, logResponseEntry);
        }

        private static async Task AppendLogSafelyAsync(string path, string logMessage)
        {
            await _fileLock.WaitAsync();
            try
            {
                await File.AppendAllTextAsync(path, logMessage, Encoding.UTF8);
            }
            finally
            {
                _fileLock.Release();
            }

        }
    }
}
