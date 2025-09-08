using Neo.Models;
using Microsoft.EntityFrameworkCore;

namespace Neo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options) 
        { 
        }

        // DbSet for Users
        public DbSet<User> Users { get; set; }

        // Uncomment and add these later when you have Course and Enrollment models
        public DbSet<Course> Courses { get; set; }
        // public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Users table
            modelBuilder.Entity<User>().ToTable("Users");

            // Configure relationships when Course and Enrollment models exist
            /*
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany()
                .HasForeignKey(e => e.CourseId);
            */
        }
    }
}
