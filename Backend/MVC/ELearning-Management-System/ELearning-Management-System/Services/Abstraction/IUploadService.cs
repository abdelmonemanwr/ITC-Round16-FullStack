namespace ELearning_Management_System.Services.Abstraction
{
    public interface IUploadService
    {
        Task<string> UploadFileAsync(IFormFile file);
    }
}
