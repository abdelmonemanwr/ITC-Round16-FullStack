using System.ComponentModel.DataAnnotations;

namespace ELearning_Management_System.ViewModels
{
    public class UploadViewModel
    {
        [Required(ErrorMessage = "Please upload profile picture.")]
        [Display(Name = "Profile Picture")]
        [DataType(DataType.Upload)]
        public IFormFile File { get; set; } = default!;
    }
}
