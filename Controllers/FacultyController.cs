using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using havells_portal.Models;
using havells_portal.Data;

namespace havells_portal.Controllers;

[Authorize(Roles = "Faculty")]
public class FacultyController : Controller
{
    private readonly ApplicationDbContext _context;

    public FacultyController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return RedirectToAction("Logout", "Account");
        }

        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            return RedirectToAction("Logout", "Account");
        }

        var faculty = await _context.Faculties.FirstOrDefaultAsync(f => f.UserId == userId);

        if (faculty == null)
        {
            return NotFound();
        }

        var assignments = await _context.FacultyStudentSubjectMappings
            .Include(x => x.Student)
                .ThenInclude(s => s!.BatchRef)
            .Include(x => x.Subject)
            .Where(x => x.FacultyId == faculty.Id && x.IsActive)
            .OrderBy(x => x.Subject!.Name)
            .ThenBy(x => x.Student!.FullName)
            .ToListAsync();

        ViewBag.FullName = faculty.FullName;
        ViewBag.Email = user.Email;
        ViewBag.Assignments = assignments;
        ViewBag.AssignedStudentsCount = assignments.Select(x => x.StudentId).Distinct().Count();
        ViewBag.AssignedSubjectsCount = assignments.Select(x => x.SubjectId).Distinct().Count();

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return RedirectToAction("Logout", "Account");
        }

        var faculty = await _context.Faculties
            .Include(f => f.User)
            .FirstOrDefaultAsync(f => f.UserId == userId);

        if (faculty == null)
        {
            return NotFound();
        }

        return View(faculty);
    }

    [HttpGet]
    public async Task<IActionResult> MyLibrary()
    {
        int userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var faculty = await _context.Faculties
            .Include(f => f.BookIssues)
            .ThenInclude(bi => bi.LibraryBook)
            .FirstOrDefaultAsync(f => f.UserId == userId);

        if (faculty == null) return NotFound();

        ViewBag.AvailableBooks = await _context.LibraryBooks
            .Where(b => b.IsActive)
            .OrderBy(b => b.Title)
            .ToListAsync();

        return View(faculty);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestBook(int bookId)
    {
        int userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var faculty = await _context.Faculties.FirstOrDefaultAsync(f => f.UserId == userId);
        if (faculty == null) return NotFound();

        var book = await _context.LibraryBooks.FindAsync(bookId);

        if (book == null || book.AvailableCopies <= 0)
        {
            TempData["ErrorMessage"] = "Book is not available.";
            return RedirectToAction(nameof(MyLibrary));
        }

        bool alreadyRequested = await _context.BookIssues.AnyAsync(i =>
            i.FacultyId == faculty.Id &&
            i.LibraryBookId == bookId &&
            (i.Status == "Pending" || i.Status == "Approved"));

        if (alreadyRequested)
        {
            TempData["ErrorMessage"] = "You already requested or issued this book.";
            return RedirectToAction(nameof(MyLibrary));
        }

        _context.BookIssues.Add(new BookIssue
        {
            FacultyId = faculty.Id,
            LibraryBookId = bookId,
            Status = "Pending",
            RequestDate = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Book request sent to admin.";
        return RedirectToAction(nameof(MyLibrary));
    }

    [HttpGet]
    public async Task<IActionResult> ManageAttendance(int? subjectId, int? batchId, DateTime? date)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return RedirectToAction("Logout", "Account");
        }

        var faculty = await _context.Faculties.FirstOrDefaultAsync(f => f.UserId == userId);

        if (faculty == null)
        {
            return NotFound();
        }

        var assignedSubjects = await _context.FacultyStudentSubjectMappings
            .Include(x => x.Subject)
            .Where(x => x.FacultyId == faculty.Id && x.IsActive)
            .Select(x => x.Subject!)
            .Distinct()
            .OrderBy(x => x.Name)
            .ToListAsync();

        var assignedBatches = await _context.FacultyStudentSubjectMappings
            .Include(x => x.Student)
            .Where(x => x.FacultyId == faculty.Id && x.IsActive && x.Student != null && x.Student.BatchId != null)
            .Select(x => x.Student!.BatchRef!)
            .Distinct()
            .OrderBy(x => x.Name)
            .ToListAsync();

        ViewBag.AssignedSubjects = assignedSubjects;
        ViewBag.AssignedBatches = assignedBatches;
        ViewBag.SelectedSubjectId = subjectId;
        ViewBag.SelectedBatchId = batchId;
        ViewBag.SelectedDate = (date ?? DateTime.Today).ToString("yyyy-MM-dd");

        if (subjectId == null || subjectId <= 0 || batchId == null || batchId <= 0)
        {
            ViewBag.AssignedStudents = new List<FacultyStudentSubjectMapping>();
            ViewBag.ExistingAttendance = new Dictionary<int, bool>();
            return View();
        }

        var selectedDate = (date ?? DateTime.Today).Date;

        var assignedStudents = await _context.FacultyStudentSubjectMappings
            .Include(x => x.Student)
            .Include(x => x.Subject)
            .Where(x => x.FacultyId == faculty.Id &&
                        x.SubjectId == subjectId &&
                        x.IsActive &&
                        x.Student != null &&
                        x.Student.BatchId == batchId)
            .OrderBy(x => x.Student!.FullName)
            .ToListAsync();

        var existingAttendance = await _context.Attendances
            .Where(a => a.FacultyId == faculty.Id &&
                        a.SubjectId == subjectId &&
                        a.AttendanceDate == selectedDate)
            .ToDictionaryAsync(a => a.StudentId, a => a.IsPresent);

        ViewBag.AssignedStudents = assignedStudents;
        ViewBag.ExistingAttendance = existingAttendance;

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAttendance(int subjectId, int batchId, DateTime attendanceDate, List<int> studentIds, List<int> presentStudentIds)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return RedirectToAction("Logout", "Account");
        }

        var faculty = await _context.Faculties.FirstOrDefaultAsync(f => f.UserId == userId);

        if (faculty == null)
        {
            return NotFound();
        }

        if (studentIds == null || !studentIds.Any())
        {
            TempData["ErrorMessage"] = "No students found for attendance.";
            return RedirectToAction(nameof(ManageAttendance), new { subjectId, batchId, date = attendanceDate.ToString("yyyy-MM-dd") });
        }

        presentStudentIds ??= new List<int>();

        foreach (var studentId in studentIds)
        {
            bool isAssigned = await _context.FacultyStudentSubjectMappings.AnyAsync(x =>
                x.FacultyId == faculty.Id &&
                x.StudentId == studentId &&
                x.SubjectId == subjectId &&
                x.IsActive);

            if (!isAssigned)
            {
                continue;
            }

            var existing = await _context.Attendances.FirstOrDefaultAsync(a =>
                a.FacultyId == faculty.Id &&
                a.StudentId == studentId &&
                a.SubjectId == subjectId &&
                a.AttendanceDate == attendanceDate.Date);

            bool isPresent = presentStudentIds.Contains(studentId);

            if (existing == null)
            {
                _context.Attendances.Add(new Attendance
                {
                    FacultyId = faculty.Id,
                    StudentId = studentId,
                    SubjectId = subjectId,
                    AttendanceDate = attendanceDate.Date,
                    IsPresent = isPresent,
                    MarkedAt = DateTime.UtcNow
                });
            }
            else
            {
                existing.IsPresent = isPresent;
                existing.MarkedAt = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Attendance saved successfully.";
        return RedirectToAction(nameof(ManageAttendance), new { subjectId, date = attendanceDate.ToString("yyyy-MM-dd") });
    }
}
