using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using havells_portal.Data;
using havells_portal.Models;

namespace havells_portal.Controllers;

[Authorize(Roles = "User")]
public class UserController : Controller
{
    private readonly ApplicationDbContext _context;

    public UserController(ApplicationDbContext context)
    {
        _context = context;
    }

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

        var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

        ViewBag.FullName = student?.FullName ?? "Valued Student";
        ViewBag.Email = user.Email;
        ViewBag.FeeAmount = 250000m;
        ViewBag.IsFeePaid = HttpContext.Session.GetString("StudentFeePaid") == "true";
        ViewBag.FeeMessage = TempData["FeePaymentMessage"] as string;

        if (student != null)
        {
            var attendanceRecords = await _context.Attendances
                .Include(a => a.Subject)
                .Include(a => a.Faculty)
                .Where(a => a.StudentId == student.Id)
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();

            ViewBag.AttendanceRecords = attendanceRecords;

            ViewBag.TotalAttendance = attendanceRecords.Count;
            ViewBag.PresentAttendance = attendanceRecords.Count(a => a.IsPresent);
            ViewBag.AbsentAttendance = attendanceRecords.Count(a => !a.IsPresent);
            var subjectWiseAttendance = attendanceRecords
    .GroupBy(a => new
    {
        a.SubjectId,
        SubjectName = a.Subject != null ? a.Subject.Name : "Unknown Subject"
    })
    .Select(g => new
    {
        SubjectName = g.Key.SubjectName,
        Total = g.Count(),
        Present = g.Count(x => x.IsPresent),
        Absent = g.Count(x => !x.IsPresent),
        Percentage = g.Count() > 0
            ? (g.Count(x => x.IsPresent) * 100 / g.Count())
            : 0
    })
    .ToList();

            ViewBag.SubjectWiseAttendance = subjectWiseAttendance;
        }

        return View();
    }

    [HttpGet]
    public IActionResult Payment()
    {
        var model = new FeePaymentViewModel
        {
            Amount = 250000m
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Payment(FeePaymentViewModel model)
    {
        model.Amount = 250000m;

        if (string.IsNullOrWhiteSpace(model.PaymentMethod))
        {
            ModelState.AddModelError(nameof(model.PaymentMethod), "Select a payment option.");
        }

        if (model.PaymentMethod == "DebitCard" || model.PaymentMethod == "CreditCard")
        {
            if (string.IsNullOrWhiteSpace(model.CardNumber) || model.CardNumber.Replace(" ", "").Length < 12)
            {
                ModelState.AddModelError(nameof(model.CardNumber), "Enter a valid card number.");
            }

            if (string.IsNullOrWhiteSpace(model.CVV) || model.CVV.Length < 3)
            {
                ModelState.AddModelError(nameof(model.CVV), "Enter a valid CVV.");
            }

            if (string.IsNullOrWhiteSpace(model.PIN) || model.PIN.Length < 4)
            {
                ModelState.AddModelError(nameof(model.PIN), "Enter a valid PIN.");
            }
        }
        else if (model.PaymentMethod == "UPI")
        {
            if (string.IsNullOrWhiteSpace(model.UpiId) || !model.UpiId.Contains("@"))
            {
                ModelState.AddModelError(nameof(model.UpiId), "Enter a valid UPI ID.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        HttpContext.Session.SetString("StudentFeePaid", "true");
        TempData["FeePaymentMessage"] = "Fee payment completed successfully through the simulated payment flow.";

        var delaySeconds = new Random().Next(3, 11);
        ViewBag.DelaySeconds = delaySeconds;
        ViewBag.PaymentMethod = model.PaymentMethod;

        return View("PaymentProcessing", model);
    }

    [HttpGet]
    public async Task<IActionResult> Attendance()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return RedirectToAction("Logout", "Account");
        }

        var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
        if (student == null)
        {
            return RedirectToAction("Logout", "Account");
        }

        var attendanceRecords = await _context.Attendances
            .Include(a => a.Subject)
            .Include(a => a.Faculty)
            .Where(a => a.StudentId == student.Id)
            .OrderByDescending(a => a.AttendanceDate)
            .ToListAsync();

        return View(attendanceRecords);
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return RedirectToAction("Logout", "Account");
        }

        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpGet]
    public async Task<IActionResult> MyLibrary()
    {
        int userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var student = await _context.Students
            .Include(s => s.BookIssues)
            .ThenInclude(bi => bi.LibraryBook)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null) return NotFound();

        ViewBag.AvailableBooks = await _context.LibraryBooks
            .Where(b => b.IsActive)
            .OrderBy(b => b.Title)
            .ToListAsync();

        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestBook(int bookId)
    {
        int userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
        if (student == null) return NotFound();

        var book = await _context.LibraryBooks.FindAsync(bookId);

        if (book == null || book.AvailableCopies <= 0)
        {
            TempData["ErrorMessage"] = "Book is not available.";
            return RedirectToAction(nameof(MyLibrary));
        }

        bool alreadyRequested = await _context.BookIssues.AnyAsync(i =>
            i.StudentId == student.Id &&
            i.LibraryBookId == bookId &&
            (i.Status == "Pending" || i.Status == "Approved"));

        if (alreadyRequested)
        {
            TempData["ErrorMessage"] = "You already requested or issued this book.";
            return RedirectToAction(nameof(MyLibrary));
        }

        _context.BookIssues.Add(new BookIssue
        {
            StudentId = student.Id,
            LibraryBookId = bookId,
            Status = "Pending",
            RequestDate = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Book request sent to admin.";
        return RedirectToAction(nameof(MyLibrary));
    }
}
