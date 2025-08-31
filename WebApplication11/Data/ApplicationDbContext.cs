using Microsoft.EntityFrameworkCore;
using WebApplication11.Models;

namespace WebApplication11.Data;

public class ApplicationDbContext (DbContextOptions<ApplicationDbContext> options): DbContext(options)
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>().HasMany(x => x.Students).WithOne(x => x.Course).HasForeignKey(x => x.CourseId);
        modelBuilder.Entity<Student>().HasOne(x => x.Course).WithMany(x => x.Students).HasForeignKey(x => x.CourseId);
        base.OnModelCreating(modelBuilder);
    }
}