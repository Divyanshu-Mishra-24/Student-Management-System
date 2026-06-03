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
    public DbSet<Student> Students { get; set; }
    public DbSet<Faculty> Faculties { get; set; }
    public DbSet<Admin> Admins { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Map entity User to table 'tblUser'
        modelBuilder.Entity<User>().ToTable("tblUser");

        // Enforce Unique Index constraint on Email address for User
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Map entity Student to table 'tblStudent'
        modelBuilder.Entity<Student>().ToTable("tblStudent");

        // Enforce Unique Index constraint on Email address for Student
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.Email)
            .IsUnique();

        // Map entity Faculty to table 'tblFaculty'
        modelBuilder.Entity<Faculty>().ToTable("tblFaculty");

        // Enforce Unique Index constraint on Email address for Faculty
        modelBuilder.Entity<Faculty>()
            .HasIndex(f => f.Email)
            .IsUnique();

        // Map entity Admin to table 'tblAdmin'
        modelBuilder.Entity<Admin>().ToTable("tblAdmin");

        // Enforce Unique Index constraint on Email address for Admin
        modelBuilder.Entity<Admin>()
            .HasIndex(a => a.Email)
            .IsUnique();
    }
}
