using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace havells_portal.Controllers;

[Authorize(Roles = "User")]
public class UserController : Controller
{
    public IActionResult Index()
    {
        // Personalized welcome details using claims
        var fullName = User.FindFirst("FullName")?.Value ?? "Valued User";
        var email = User.Identity?.Name ?? "N/A";
        
        ViewBag.FullName = fullName;
        ViewBag.Email = email;
        
        return View();
    }
}
