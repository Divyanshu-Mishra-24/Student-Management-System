using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using havells_portal.Data;

var builder = WebApplication.CreateBuilder(args);

// Register Entity Framework DbContext using the DefaultConnection string
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });

// Configure Session State services
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add MVC Controllers and Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Ensure the Database is automatically created on application startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        // Apply pending migrations and create database if it doesn't exist
        context.Database.Migrate();

        if (!context.Departments.Any())
        {
            context.Departments.AddRange(
                new havells_portal.Models.Department { Name = "Computer Science", Code = "CSE" },
                new havells_portal.Models.Department { Name = "Electrical Engineering", Code = "EEE" },
                new havells_portal.Models.Department { Name = "Mechanical Engineering", Code = "ME" },
                new havells_portal.Models.Department { Name = "Civil Engineering", Code = "CE" },
                new havells_portal.Models.Department { Name = "Electronics", Code = "ECE" }
            );

            context.SaveChanges();
        }

        if (!context.Batches.Any())
        {
            context.Batches.AddRange(
                new havells_portal.Models.Batch { Name = "Batch-1", IsActive = true },
                new havells_portal.Models.Batch { Name = "Batch-2", IsActive = true },
                new havells_portal.Models.Batch { Name = "Batch-3", IsActive = true },
                new havells_portal.Models.Batch { Name = "Batch-4", IsActive = true }
            );

            context.SaveChanges();
        }


        // Seed Default Admin (system@admin.in)
        if (!context.Users.Any(u => u.Email == "system@admin.in"))
        {
            var user = new havells_portal.Models.User
            {
                Email = "system@admin.in",
                Password = BCrypt.Net.BCrypt.HashPassword("AdminPassword123"),
                Role = "Admin",
                IsProfileComplete = true
            };
            context.Users.Add(user);
            context.SaveChanges();

            context.Admins.Add(new havells_portal.Models.Admin
            {
                UserId = user.Id,
                FullName = "System Administrator",
                Phone = "+91 99999 99999",
                Department = "Information Technology",
                Gender = "Male",
                OrganizationId = 1,
                AdminLevel = "SuperAdmin",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            });
        }

        // Seed Default Faculty (dean@ddn.in)
        if (!context.Users.Any(u => u.Email == "dean@ddn.in"))
        {
            var user = new havells_portal.Models.User
            {
                Email = "dean@ddn.in",
                Password = BCrypt.Net.BCrypt.HashPassword("FacultyPassword123"),
                Role = "Faculty",
                IsProfileComplete = true
            };
            context.Users.Add(user);
            context.SaveChanges();

            context.Faculties.Add(new havells_portal.Models.Faculty
            {
                UserId = user.Id,
                FullName = "Academic Dean",
                Phone = "+91 88888 88888",
                Department = "Computer Science",
                FacultyId = "CS-DEAN-01",
                Gender = "Male",
                Qualification = "Ph.D. in CS",
                OrganizationId = 1,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            });
        }

        // Seed Default Standard User (member@user.in)
        if (!context.Users.Any(u => u.Email == "member@user.in"))
        {
            var user = new havells_portal.Models.User
            {
                Email = "member@user.in",
                Password = BCrypt.Net.BCrypt.HashPassword("UserPassword123"),
                Role = "User",
                IsProfileComplete = true
            };
            context.Users.Add(user);
            context.SaveChanges();

            context.Students.Add(new havells_portal.Models.Student
            {
                UserId = user.Id,
                FullName = "Standard Member",
                Phone = "+91 77777 77777",
                Department = "Electrical Engineering",
                StudentId = "EE-MEMBER-01",
                Gender = "Male",
                OrganizationId = 1,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            });
        }

        context.SaveChanges();

        // Seed Library Books & Book Issues
        if (!context.LibraryBooks.Any())
        {
            var book1 = new havells_portal.Models.LibraryBook { Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", ISBN = "978-0262033848" };
            var book2 = new havells_portal.Models.LibraryBook { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "978-0132350884" };
            var book3 = new havells_portal.Models.LibraryBook { Title = "Design Patterns", Author = "Erich Gamma", ISBN = "978-0201633610" };
            var book4 = new havells_portal.Models.LibraryBook { Title = "Artificial Intelligence: A Modern Approach", Author = "Stuart Russell", ISBN = "978-0136042594" };
            var book5 = new havells_portal.Models.LibraryBook { Title = "The Pragmatic Programmer", Author = "Andy Hunt", ISBN = "978-0135957059" };

            context.LibraryBooks.AddRange(book1, book2, book3, book4, book5);
            context.SaveChanges();

            // Seed Book Issues for Default Student (member@user.in)
            var student = context.Students.FirstOrDefault(s => s.StudentId == "EE-MEMBER-01");
            if (student != null)
            {
                context.BookIssues.AddRange(
                    new havells_portal.Models.BookIssue
                    {
                        StudentId = student.Id,
                        LibraryBookId = book1.Id,
                        IssueDate = DateTime.UtcNow.AddDays(-10),
                        DeadlineDate = DateTime.UtcNow.AddDays(4),
                        Status = "Issued",
                        Fine = 0
                    },
                    new havells_portal.Models.BookIssue
                    {
                        StudentId = student.Id,
                        LibraryBookId = book2.Id,
                        IssueDate = DateTime.UtcNow.AddDays(-20),
                        DeadlineDate = DateTime.UtcNow.AddDays(-5),
                        ReturnDate = DateTime.UtcNow.AddDays(-2),
                        Status = "Returned",
                        Fine = 50.00m
                    }
                );
            }

            // Seed Book Issues for Default Faculty (dean@ddn.in)
            var faculty = context.Faculties.FirstOrDefault(f => f.FacultyId == "CS-DEAN-01");
            if (faculty != null)
            {
                context.BookIssues.AddRange(
                    new havells_portal.Models.BookIssue
                    {
                        FacultyId = faculty.Id,
                        LibraryBookId = book3.Id,
                        IssueDate = DateTime.UtcNow.AddDays(-5),
                        DeadlineDate = DateTime.UtcNow.AddDays(9),
                        Status = "Issued",
                        Fine = 0
                    },
                    new havells_portal.Models.BookIssue
                    {
                        FacultyId = faculty.Id,
                        LibraryBookId = book4.Id,
                        IssueDate = DateTime.UtcNow.AddDays(-15),
                        DeadlineDate = DateTime.UtcNow.AddDays(-1),
                        Status = "Issued",
                        Fine = 100.00m
                    }
                );
            }

            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while creating/migrating the database.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Authentication middleware MUST execute before Authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Session middleware
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
