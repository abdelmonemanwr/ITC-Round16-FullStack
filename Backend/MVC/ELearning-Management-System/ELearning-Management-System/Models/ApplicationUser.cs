using Microsoft.AspNetCore.Identity;

namespace ELearning_Management_System.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string? Address { get; set; }
    }
}
