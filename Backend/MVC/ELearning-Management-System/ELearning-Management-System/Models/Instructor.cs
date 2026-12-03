using System.ComponentModel.DataAnnotations;

namespace ELearning_Management_System.Models
{
    public class Instructor : BaseEntity
    {
        [DataType(DataType.EmailAddress)]
        [StringLength(25, ErrorMessage = "Email cannot exceed 25 characters.")]
        public string Email { get; set; } = string.Empty;

        [StringLength(15, ErrorMessage = "PhoneNumber cannot exceed 15 characters.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "ImageUrl cannot exceed 50 characters.")]
        public string? ImageUrl { get; set; }

        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
    }
}
