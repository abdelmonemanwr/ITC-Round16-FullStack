using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ELearning_Management_System.Models
{
    public class MiniLMSContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public MiniLMSContext() : base()
        {
        }

        public MiniLMSContext(DbContextOptions<MiniLMSContext> options) : base(options)
        {
        }

        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Instructor> Instructors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseLazyLoadingProxies().UseSqlServer();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<AspNetUserLogins>().HasKey(l => new { l.LoginProvider, l.ProviderKey });

        }
    }
}
