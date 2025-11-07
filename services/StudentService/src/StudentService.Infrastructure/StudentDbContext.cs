using Microsoft.EntityFrameworkCore;
using StudentService.Domain;

namespace StudentService.Infrastructure
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().OwnsMany(s => s.Guardians);
            modelBuilder.Entity<Student>().OwnsMany(s => s.Enrollments);
        }
    }
}
