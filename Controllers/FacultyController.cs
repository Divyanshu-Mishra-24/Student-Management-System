using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace havells_portal.Controllers;

[Authorize(Roles = "Faculty")]
public class FacultyController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        // Retrieve Faculty Claims info
        var fullName = User.FindFirst("FullName")?.Value ?? "Faculty Member";
        var email = User.Identity?.Name ?? "faculty@ddn.in";

        ViewBag.FullName = fullName;
        ViewBag.Email = email;

        return View();
    }
}
