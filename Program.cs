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
        
        // Ensure the database schema exists (it will not drop existing database data)
        context.Database.EnsureCreated();

        // Seed Default Admin (system@admin.in)
        if (!context.Users.Any(u => u.Email == "system@admin.in"))
        {
            context.Users.Add(new havells_portal.Models.User
            {
                FullName = "System Administrator",
                Email = "system@admin.in",
                Password = BCrypt.Net.BCrypt.HashPassword("AdminPassword123"),
                Role = "Admin"
            });
        }

        // Seed Default Faculty (dean@ddn.in)
        if (!context.Users.Any(u => u.Email == "dean@ddn.in"))
        {
            context.Users.Add(new havells_portal.Models.User
            {
                FullName = "Academic Dean",
                Email = "dean@ddn.in",
                Password = BCrypt.Net.BCrypt.HashPassword("FacultyPassword123"),
                Role = "Faculty"
            });
        }

        // Seed Default Standard User (member@user.in)
        if (!context.Users.Any(u => u.Email == "member@user.in"))
        {
            context.Users.Add(new havells_portal.Models.User
            {
                FullName = "Standard Member",
                Email = "member@user.in",
                Password = BCrypt.Net.BCrypt.HashPassword("UserPassword123"),
                Role = "User"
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
