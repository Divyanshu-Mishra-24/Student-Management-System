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
