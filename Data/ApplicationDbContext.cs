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
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<FacultyStudentSubjectMapping> FacultyStudentSubjectMappings { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<Batch> Batches { get; set; }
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

        modelBuilder.Entity<Batch>().ToTable("tblBatch");

        modelBuilder.Entity<Student>()
            .HasOne(s => s.DepartmentRef)
            .WithMany(d => d.Students)
            .HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.BatchRef)
            .WithMany(b => b.Students)
            .HasForeignKey(s => s.BatchId)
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
    .HasOne(bi => bi.LibraryBook)
    .WithMany(b => b.BookIssues)
    .HasForeignKey(bi => bi.LibraryBookId)
    .OnDelete(DeleteBehavior.Restrict);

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

        modelBuilder.Entity<Subject>().ToTable("tblSubject");

        modelBuilder.Entity<FacultyStudentSubjectMapping>()
            .ToTable("tblFacultyStudentSubjectMapping");

        modelBuilder.Entity<FacultyStudentSubjectMapping>()
            .HasIndex(x => new { x.FacultyId, x.StudentId, x.SubjectId })
            .IsUnique();

        modelBuilder.Entity<FacultyStudentSubjectMapping>()
            .HasOne(x => x.Faculty)
            .WithMany(f => f.FacultyStudentSubjectMappings)
            .HasForeignKey(x => x.FacultyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FacultyStudentSubjectMapping>()
            .HasOne(x => x.Student)
            .WithMany(s => s.FacultyStudentSubjectMappings)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FacultyStudentSubjectMapping>()
            .HasOne(x => x.Subject)
            .WithMany(s => s.FacultyStudentSubjectMappings)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Attendance>().ToTable("tblAttendance");

        modelBuilder.Entity<Attendance>()
            .HasIndex(a => new { a.FacultyId, a.StudentId, a.SubjectId, a.AttendanceDate })
            .IsUnique();

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Faculty)
            .WithMany()
            .HasForeignKey(a => a.FacultyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Student)
            .WithMany()
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Subject)
            .WithMany()
            .HasForeignKey(a => a.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}
