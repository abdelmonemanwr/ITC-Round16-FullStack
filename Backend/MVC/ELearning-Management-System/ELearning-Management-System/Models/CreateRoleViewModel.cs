using System.ComponentModel.DataAnnotations;

namespace ELearning_Management_System.Models
{
    public class CreateRoleViewModel
    {
        [Required(ErrorMessage = "Role name is required")]
        [StringLength(10, MinimumLength = 3, ErrorMessage = "Role name must be between 3 and 10 characters")]
        public string RoleName { get; set; } = string.Empty;
    }
}
