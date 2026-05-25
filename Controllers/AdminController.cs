using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using havells_portal.Data;

namespace havells_portal.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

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
}
