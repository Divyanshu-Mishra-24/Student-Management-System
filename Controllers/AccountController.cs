using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using havells_portal.Data;
using havells_portal.Models;

namespace havells_portal.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AccountController> _logger;

    public AccountController(ApplicationDbContext context, ILogger<AccountController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Register()
    {
        TempData["ErrorMessage"] = "Public registration is disabled. Please contact your system administrator to register.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        TempData["ErrorMessage"] = "Public registration is disabled. Please contact your system administrator to register.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToDashboard(User.FindFirst(ClaimTypes.Role)?.Value);
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            string emailLower = model.Email.ToLower().Trim();
            // Find user in database by Email
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == emailLower);
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
            {
                ModelState.AddModelError("", "Invalid email address or password.");
                return View(model);
            }

            string fullName = "Pending Registration";
            if (user.IsProfileComplete)
            {
                if (user.Role == "Admin")
                {
                    var adminProf = await _context.Admins.FirstOrDefaultAsync(a => a.UserId == user.Id);
                    if (adminProf != null) fullName = adminProf.FullName;
                }
                else if (user.Role == "Faculty")
                {
                    var facultyProf = await _context.Faculties.FirstOrDefaultAsync(f => f.UserId == user.Id);
                    if (facultyProf != null) fullName = facultyProf.FullName;
                }
                else
                {
                    var studentProf = await _context.Students.FirstOrDefaultAsync(s => s.UserId == user.Id);
                    if (studentProf != null) fullName = studentProf.FullName;
                }
            }

            // Create claims mapping
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim("FullName", fullName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
            };

            // Sign in
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            // Set Session state
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("FullName", fullName);
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetString("IsProfileComplete", user.IsProfileComplete.ToString());

            _logger.LogInformation($"User {user.Email} logged in with role {user.Role}.");

            // If profile is not complete, redirect to complete registration
            if (!user.IsProfileComplete)
            {
                TempData["InfoMessage"] = "Welcome! Please complete your profile to continue.";
                return RedirectToAction(nameof(CompleteRegistration));
            }

            return RedirectToDashboard(user.Role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during user login");
            ModelState.AddModelError("", "An unexpected error occurred during login.");
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [HttpGet]
    [Authorize]
    public IActionResult ChangePassword()
    {
        return View();
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            // Retrieve User Identifier from Claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction(nameof(Logout));
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return RedirectToAction(nameof(Logout));
            }

            // Verify current password
            if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.Password))
            {
                ModelState.AddModelError("CurrentPassword", "Current password is incorrect.");
                return View(model);
            }

            // Hash and update to new password
            user.Password = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            ViewBag.SuccessMessage = "Password successfully changed!";
            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while changing password");
            ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            return View(model);
        }
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> CompleteRegistration()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return RedirectToAction(nameof(Logout));
        }

        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return RedirectToAction(nameof(Logout));
        }

        var model = new CompleteRegistrationViewModel
        {
            FullName = "",
            Phone = "",
            Department = "",
            EmployeeOrStudentId = "",
            Gender = ""
        };

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteRegistration(CompleteRegistrationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction(nameof(Logout));
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return RedirectToAction(nameof(Logout));
            }

            // Update user profile completion state
            user.IsProfileComplete = true;
            _context.Users.Update(user);

            // Create role-specific profile record
            if (user.Role == "Admin")
            {
                var admin = new Admin
                {
                    UserId = user.Id,
                    FullName = model.FullName.Trim(),
                    Phone = model.Phone.Trim(),
                    Department = model.Department.Trim(),
                    Gender = model.Gender.Trim(),
                    OrganizationId = 1,
                    AdminLevel = "Admin",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                _context.Admins.Add(admin);
            }
            else if (user.Role == "Faculty")
            {
                var faculty = new Faculty
                {
                    UserId = user.Id,
                    FullName = model.FullName.Trim(),
                    Phone = model.Phone.Trim(),
                    Department = model.Department.Trim(),
                    FacultyId = model.EmployeeOrStudentId.Trim(),
                    Gender = model.Gender.Trim(),
                    Qualification = "Pending",
                    OrganizationId = 1,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                _context.Faculties.Add(faculty);
            }
            else
            {
                var student = new Student
                {
                    UserId = user.Id,
                    FullName = model.FullName.Trim(),
                    Phone = model.Phone.Trim(),
                    Department = model.Department.Trim(),
                    StudentId = model.EmployeeOrStudentId.Trim(),
                    Gender = model.Gender.Trim(),
                    OrganizationId = 1,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                _context.Students.Add(student);
            }

            await _context.SaveChangesAsync();

            // Re-issue cookie authentication claims upon successful profile completion
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim("FullName", model.FullName.Trim()),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            // Also update the session state
            HttpContext.Session.SetString("FullName", model.FullName.Trim());
            HttpContext.Session.SetString("IsProfileComplete", "True");

            TempData["SuccessMessage"] = "Profile registration completed successfully!";
            return RedirectToDashboard(user.Role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while completing registration");
            ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            return View(model);
        }
    }

    private IActionResult RedirectToDashboard(string? role)
    {
        if (role == "Admin")
        {
            return RedirectToAction("Index", "Admin");
        }
        if (role == "Faculty")
        {
            return RedirectToAction("Index", "Faculty");
        }
        return RedirectToAction("Index", "User");
    }
}
