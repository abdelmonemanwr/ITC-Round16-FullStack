using System.ComponentModel.DataAnnotations;

namespace ELearning_Management_System.ViewModels
{
    public class CreateStudentViewModel
    {
        [Display(Name="Student Name")]
        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters.")]
        public string StName { get; set; } = string.Empty;
        
        public string? StAddress { get; set; } = string.Empty;

        [Display(Name = "Student Email")]
        [DataType(DataType.EmailAddress)]
        public string StEmail { get; set; } = string.Empty;

        public string StPhoneNumber { get; set; } = string.Empty;
    }
}
