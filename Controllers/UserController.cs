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
