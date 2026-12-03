using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELearning_Management_System.Models
{
    public class Student : BaseEntity
    {
        [StringLength(25, ErrorMessage = "Email cannot exceed 25 characters.")]
        public string Email { get; set; } = string.Empty;

        [StringLength(15, ErrorMessage = "PhoneNumber cannot exceed 15 characters.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Address cannot exceed 50 characters.")]
        public string? Address { get; set; }

        [StringLength(50, ErrorMessage = "ImageUrl cannot exceed 50 characters.")]
        public string? ImageUrl { get; set; }

        [ForeignKey("Dept")]
        public int? DeptId { get; set; }
        public virtual Department? Dept { get; set; } 
    }
}
