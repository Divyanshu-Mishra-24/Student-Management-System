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

    private async Task PopulateIndexViewBag(List<User> users)
    {
        var adminNames = await _context.Admins.ToDictionaryAsync(a => a.UserId, a => a.FullName);
        var facultyNames = await _context.Faculties.ToDictionaryAsync(f => f.UserId, f => f.FullName);
        var studentNames = await _context.Students.ToDictionaryAsync(s => s.UserId, s => s.FullName);

        var names = new Dictionary<int, string>();
        foreach (var user in users)
        {
            if (user.Role == "Admin" && adminNames.TryGetValue(user.Id, out var name))
            {
                names[user.Id] = name;
            }
            else if (user.Role == "Faculty" && facultyNames.TryGetValue(user.Id, out name))
            {
                names[user.Id] = name;
            }
            else if (user.Role == "User" && studentNames.TryGetValue(user.Id, out name))
            {
                names[user.Id] = name;
            }
            else
            {
                names[user.Id] = "Pending Registration";
            }
        }

        ViewBag.UserNames = names;
        ViewBag.TotalUsers = users.Count;
        ViewBag.AdminCount = users.Count(u => u.Role == "Admin");
        ViewBag.FacultyCount = users.Count(u => u.Role == "Faculty");
        ViewBag.RegularCount = users.Count(u => u.Role == "User");
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _context.Users.ToListAsync();
        await PopulateIndexViewBag(users);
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
            await PopulateIndexViewBag(users);
            return View("Index", users);
        }

        // Check if email already registered
        var existingUser = await _context.Users.AnyAsync(u => u.Email.ToLower() == emailLower);
        if (existingUser)
        {
            ModelState.AddModelError("Email", "Email address is already registered.");
            var users = await _context.Users.ToListAsync();
            await PopulateIndexViewBag(users);
            return View("Index", users);
        }

        try
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.TemporaryPassword);
            var user = new User
            {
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
            await PopulateIndexViewBag(users);
            return View("Index", users);
        }
    }

    // ===================== STUDENT MANAGEMENT =====================

    [HttpGet]
    public async Task<IActionResult> Students()
    {
        var students = await _context.Students.Include(s => s.User).OrderByDescending(s => s.CreatedAt).ToListAsync();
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
            var students = await _context.Students.Include(s => s.User).OrderByDescending(s => s.CreatedAt).ToListAsync();
            ViewBag.TotalStudents = students.Count;
            ViewBag.ActiveStudents = students.Count(s => s.IsActive);
            return View("Students", students);
        }

        // Check if email already registered in Users
        var existingUser = await _context.Users.AnyAsync(u => u.Email.ToLower() == emailLower);
        if (existingUser)
        {
            ModelState.AddModelError("Email", "Email address is already registered.");
            var students = await _context.Students.Include(s => s.User).OrderByDescending(s => s.CreatedAt).ToListAsync();
            ViewBag.TotalStudents = students.Count;
            ViewBag.ActiveStudents = students.Count(s => s.IsActive);
            return View("Students", students);
        }

        try
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.TemporaryPassword);

            var user = new User
            {
                Email = model.Email.Trim(),
                Password = hashedPassword,
                Role = "User",
                IsProfileComplete = true
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var student = new Student
            {
                UserId = user.Id,
                FullName = model.FullName,
                Phone = model.Phone,
                Department = model.Department,
                Batch = model.Batch,
                StudentId = model.StudentId,
                Gender = model.Gender,
                OrganizationId = 1,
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
            var students = await _context.Students.Include(s => s.User).OrderByDescending(s => s.CreatedAt).ToListAsync();
            ViewBag.TotalStudents = students.Count;
            ViewBag.ActiveStudents = students.Count(s => s.IsActive);
            return View("Students", students);
        }
    }

    // ===================== FACULTY MANAGEMENT =====================

    [HttpGet]
    public async Task<IActionResult> Faculties()
    {
        var faculties = await _context.Faculties.Include(f => f.User).OrderByDescending(f => f.CreatedAt).ToListAsync();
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
            var faculties = await _context.Faculties.Include(f => f.User).OrderByDescending(f => f.CreatedAt).ToListAsync();
            ViewBag.TotalFaculties = faculties.Count;
            ViewBag.ActiveFaculties = faculties.Count(f => f.IsActive);
            return View("Faculties", faculties);
        }

        // Check if email already registered in Users
        var existingUser = await _context.Users.AnyAsync(u => u.Email.ToLower() == emailLower);
        if (existingUser)
        {
            ModelState.AddModelError("Email", "Email address is already registered.");
            var faculties = await _context.Faculties.Include(f => f.User).OrderByDescending(f => f.CreatedAt).ToListAsync();
            ViewBag.TotalFaculties = faculties.Count;
            ViewBag.ActiveFaculties = faculties.Count(f => f.IsActive);
            return View("Faculties", faculties);
        }

        try
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.TemporaryPassword);

            var user = new User
            {
                Email = model.Email.Trim(),
                Password = hashedPassword,
                Role = "Faculty",
                IsProfileComplete = true
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var faculty = new Faculty
            {
                UserId = user.Id,
                FullName = model.FullName,
                Phone = model.Phone,
                Department = model.Department,
                Batch = model.Batch,
                FacultyId = model.FacultyId,
                Gender = model.Gender,
                Qualification = model.Qualification,
                OrganizationId = 1,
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
            var faculties = await _context.Faculties.Include(f => f.User).OrderByDescending(f => f.CreatedAt).ToListAsync();
            ViewBag.TotalFaculties = faculties.Count;
            ViewBag.ActiveFaculties = faculties.Count(f => f.IsActive);
            return View("Faculties", faculties);
        }
    }
    [HttpGet]
    public async Task<IActionResult> StudentDetails(int id)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpGet]
    public async Task<IActionResult> FacultyDetails(int id)
    {
        var faculty = await _context.Faculties
            .Include(f => f.User)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (faculty == null)
        {
            return NotFound();
        }

        return View(faculty);
    }
}
