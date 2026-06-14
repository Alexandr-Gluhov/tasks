using Microsoft.EntityFrameworkCore;
using Tasks.Api.Models;
namespace Tasks.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks { get; set; } = null!;
    public DbSet<Status> Statuses { get; set; } = null!;
    public DbSet<Priority> Priorities { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Status>().HasData(
                new Status { Id = 1, Name = "Idle" },
                new Status { Id = 2, Name = "In work" },
                new Status { Id = 3, Name = "Done" }
            );
        
        modelBuilder.Entity<Priority>().HasData(
                new Priority { Id = 1, SortOrder = 1, Name = "Idle" },
                new Priority { Id = 2, SortOrder = 2, Name = "Important" },
                new Priority { Id = 3, SortOrder = 2, Name = "Critical" }
            );
    }
}