using Microsoft.EntityFrameworkCore;

namespace Lab12.Models
{
    public class Lab12Context : DbContext
    {
        public Lab12Context(DbContextOptions<Lab12Context> options) : base(options)
        {
        }

        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Payment> Payments { get; set; }
    }
}
