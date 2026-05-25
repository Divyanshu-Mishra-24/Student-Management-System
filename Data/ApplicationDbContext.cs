using Microsoft.EntityFrameworkCore;
using havells_portal.Models;

namespace havells_portal.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Map entity User to table 'tblUser'
        modelBuilder.Entity<User>().ToTable("tblUser");

        // Enforce Unique Index constraint on Email address
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
