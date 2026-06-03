using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using havells_portal.Data;
using havells_portal.Models;

namespace havells_portal.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Premium touch: fetch users from database to display in dashboard table
        var users = await _context.Users.ToListAsync();
        
        ViewBag.TotalUsers = users.Count;
        ViewBag.AdminCount = users.Count(u => u.Role == "Admin");
        ViewBag.FacultyCount = users.Count(u => u.Role == "Faculty");
        ViewBag.RegularCount = users.Count(u => u.Role == "User");
        
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignAccount(AssignAccountViewModel model)
    {
        string emailLower = model.Email.ToLower().Trim();

        // Enforce role-domain validation alignment
        if (model.Role == "Admin" && !emailLower.Contains("@admin.in"))
        {
            ModelState.AddModelError("Email", "Admin accounts must have an email containing @admin.in");
        }
        else if (model.Role == "User" && !emailLower.Contains("@user.in"))
        {
            ModelState.AddModelError("Email", "User accounts must have an email containing @user.in");
        }
        else if (model.Role == "Faculty" && !emailLower.Contains("@ddn.in"))
        {
            ModelState.AddModelError("Email", "Faculty accounts must have an email containing @ddn.in");
        }

        if (!ModelState.IsValid)
        {
            var users = await _context.Users.ToListAsync();
            ViewBag.TotalUsers = users.Count;
            ViewBag.AdminCount = users.Count(u => u.Role == "Admin");
            ViewBag.FacultyCount = users.Count(u => u.Role == "Faculty");
            ViewBag.RegularCount = users.Count(u => u.Role == "User");
            return View("Index", users);
        }

        // Check if email already registered
        var existingUser = await _context.Users.AnyAsync(u => u.Email.ToLower() == emailLower);
        if (existingUser)
        {
            ModelState.AddModelError("Email", "Email address is already registered.");
            var users = await _context.Users.ToListAsync();
            ViewBag.TotalUsers = users.Count;
            ViewBag.AdminCount = users.Count(u => u.Role == "Admin");
            ViewBag.FacultyCount = users.Count(u => u.Role == "Faculty");
            ViewBag.RegularCount = users.Count(u => u.Role == "User");
            return View("Index", users);
        }

        try
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.TemporaryPassword);
            var user = new User
            {
                FullName = "Pending Registration",
                Email = model.Email.Trim(),
                Password = hashedPassword,
                Role = model.Role,
                IsProfileComplete = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Successfully assigned {model.Role} account for {model.Email}!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            var users = await _context.Users.ToListAsync();
            ViewBag.TotalUsers = users.Count;
            ViewBag.AdminCount = users.Count(u => u.Role == "Admin");
            ViewBag.FacultyCount = users.Count(u => u.Role == "Faculty");
            ViewBag.RegularCount = users.Count(u => u.Role == "User");
            return View("Index", users);
        }
    }

    // ===================== STUDENT MANAGEMENT =====================

    [HttpGet]
    public async Task<IActionResult> Students()
    {
        var students = await _context.Students.OrderByDescending(s => s.CreatedAt).ToListAsync();
        ViewBag.TotalStudents = students.Count;
        ViewBag.ActiveStudents = students.Count(s => s.IsActive);
        return View(students);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStudent(CreateStudentViewModel model)
    {
        string emailLower = model.Email.ToLower().Trim();

        // Enforce domain validation
        if (!emailLower.Contains("@user.in"))
        {
            ModelState.AddModelError("Email", "Student accounts must have an email containing @user.in");
        }

        if (!ModelState.IsValid)
        {
            var students = await _context.Students.OrderByDescending(s => s.CreatedAt).ToListAsync();
            ViewBag.TotalStudents = students.Count;
            ViewBag.ActiveStudents = students.Count(s => s.IsActive);
            return View("Students", students);
        }

        // Check if email already registered in Students
        var existingStudent = await _context.Students.AnyAsync(s => s.Email.ToLower() == emailLower);
        if (existingStudent)
        {
            ModelState.AddModelError("Email", "Email address is already registered as Student.");
            var students = await _context.Students.OrderByDescending(s => s.CreatedAt).ToListAsync();
            ViewBag.TotalStudents = students.Count;
            ViewBag.ActiveStudents = students.Count(s => s.IsActive);
            return View("Students", students);
        }

        try
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.TemporaryPassword);
            var student = new Student
            {
                FullName = model.FullName,
                Email = model.Email.Trim(),
                Password = hashedPassword,
                Phone = model.Phone,
                Department = model.Department,
                StudentId = model.StudentId,
                Gender = model.Gender,
                OrganizationId = 1, // Default organization ID, you can modify based on your requirements
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Successfully created student account for {model.Email}!";
            return RedirectToAction(nameof(Students));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"An error occurred: {ex.Message}");
            var students = await _context.Students.OrderByDescending(s => s.CreatedAt).ToListAsync();
            ViewBag.TotalStudents = students.Count;
            ViewBag.ActiveStudents = students.Count(s => s.IsActive);
            return View("Students", students);
        }
    }

    // ===================== FACULTY MANAGEMENT =====================

    [HttpGet]
    public async Task<IActionResult> Faculties()
    {
        var faculties = await _context.Faculties.OrderByDescending(f => f.CreatedAt).ToListAsync();
        ViewBag.TotalFaculties = faculties.Count;
        ViewBag.ActiveFaculties = faculties.Count(f => f.IsActive);
        return View(faculties);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFaculty(CreateFacultyViewModel model)
    {
        string emailLower = model.Email.ToLower().Trim();

        // Enforce domain validation
        if (!emailLower.Contains("@ddn.in"))
        {
            ModelState.AddModelError("Email", "Faculty accounts must have an email containing @ddn.in");
        }

        if (!ModelState.IsValid)
        {
            var faculties = await _context.Faculties.OrderByDescending(f => f.CreatedAt).ToListAsync();
            ViewBag.TotalFaculties = faculties.Count;
            ViewBag.ActiveFaculties = faculties.Count(f => f.IsActive);
            return View("Faculties", faculties);
        }

        // Check if email already registered in Faculties
        var existingFaculty = await _context.Faculties.AnyAsync(f => f.Email.ToLower() == emailLower);
        if (existingFaculty)
        {
            ModelState.AddModelError("Email", "Email address is already registered as Faculty.");
            var faculties = await _context.Faculties.OrderByDescending(f => f.CreatedAt).ToListAsync();
            ViewBag.TotalFaculties = faculties.Count;
            ViewBag.ActiveFaculties = faculties.Count(f => f.IsActive);
            return View("Faculties", faculties);
        }

        try
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.TemporaryPassword);
            var faculty = new Faculty
            {
                FullName = model.FullName,
                Email = model.Email.Trim(),
                Password = hashedPassword,
                Phone = model.Phone,
                Department = model.Department,
                FacultyId = model.FacultyId,
                Gender = model.Gender,
                Qualification = model.Qualification,
                OrganizationId = 1, // Default organization ID, you can modify based on your requirements
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Faculties.Add(faculty);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Successfully created faculty account for {model.Email}!";
            return RedirectToAction(nameof(Faculties));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"An error occurred: {ex.Message}");
            var faculties = await _context.Faculties.OrderByDescending(f => f.CreatedAt).ToListAsync();
            ViewBag.TotalFaculties = faculties.Count;
            ViewBag.ActiveFaculties = faculties.Count(f => f.IsActive);
            return View("Faculties", faculties);
        }
    }
}
