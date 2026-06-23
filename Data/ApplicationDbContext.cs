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
    public DbSet<Department> Departments { get; set; }
    public DbSet<LibraryBook> LibraryBooks { get; set; }
    public DbSet<BookIssue> BookIssues { get; set; }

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

        // Enforce Unique Index constraint on UserId for Student
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.UserId)
            .IsUnique();

        // Map entity Faculty to table 'tblFaculty'
        modelBuilder.Entity<Faculty>().ToTable("tblFaculty");

        // Enforce Unique Index constraint on UserId for Faculty
        modelBuilder.Entity<Faculty>()
            .HasIndex(f => f.UserId)
            .IsUnique();

        // Map entity Admin to table 'tblAdmin'
        modelBuilder.Entity<Admin>().ToTable("tblAdmin");

        // Enforce Unique Index constraint on UserId for Admin
        modelBuilder.Entity<Admin>()
            .HasIndex(a => a.UserId)
            .IsUnique();

        modelBuilder.Entity<Department>().ToTable("tblDepartment");

        modelBuilder.Entity<Department>()
            .HasIndex(d => d.Code)
            .IsUnique();

        modelBuilder.Entity<Student>()
            .HasOne(s => s.DepartmentRef)
            .WithMany(d => d.Students)
            .HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Faculty>()
            .HasOne(f => f.DepartmentRef)
            .WithMany(d => d.Faculties)
            .HasForeignKey(f => f.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        // Map library entities
        modelBuilder.Entity<LibraryBook>().ToTable("tblLibraryBook");
        modelBuilder.Entity<BookIssue>().ToTable("tblBookIssue");

        modelBuilder.Entity<BookIssue>()
            .HasOne(bi => bi.Student)
            .WithMany(s => s.BookIssues)
            .HasForeignKey(bi => bi.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookIssue>()
            .HasOne(bi => bi.Faculty)
            .WithMany(f => f.BookIssues)
            .HasForeignKey(bi => bi.FacultyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookIssue>()
            .HasOne(bi => bi.LibraryBook)
            .WithMany()
            .HasForeignKey(bi => bi.LibraryBookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
