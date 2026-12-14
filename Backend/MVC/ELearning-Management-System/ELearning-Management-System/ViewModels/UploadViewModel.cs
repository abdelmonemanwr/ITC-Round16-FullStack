using System.ComponentModel.DataAnnotations;

namespace ELearning_Management_System.ViewModels
{
    public class UploadViewModel
    {
        [Required(ErrorMessage = "Please select a file")]
        public IFormFile? File { get; set; }
    }
}
