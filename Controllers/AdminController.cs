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

    private async Task PopulateSectionManagementViewBag()
    {
        ViewBag.Sections = await _context.Students
            .Where(s => !string.IsNullOrWhiteSpace(s.Section))
            .GroupBy(s => s.Section!.Trim())
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderBy(s => s.Name)
            .ToListAsync();

        ViewBag.Students = await _context.Students
            .Where(s => s.IsActive)
            .Include(s => s.User)
            .Include(s => s.DepartmentRef)
            .OrderBy(s => s.FullName)
            .ToListAsync();

        ViewBag.Departments = await _context.Departments
            .Where(d => d.IsActive)
            .OrderBy(d => d.Name)
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Sections()
    {
        await PopulateSectionManagementViewBag();
        return View();
    }

    [HttpGet]
    public IActionResult Batches()
    {
        return RedirectToAction(nameof(Sections));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSection(string name, List<int>? selectedStudentIds)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["ErrorMessage"] = "Section name is required.";
            return RedirectToAction(nameof(Sections));
        }

        var normalizedName = name.Trim();
        if (selectedStudentIds == null || !selectedStudentIds.Any())
        {
            TempData["ErrorMessage"] = "Please select at least one student to assign to the new section.";
            return RedirectToAction(nameof(Sections));
        }

        var studentsToAssign = await _context.Students
            .Where(s => selectedStudentIds.Contains(s.Id))
            .ToListAsync();

        foreach (var student in studentsToAssign)
        {
            student.Section = normalizedName;
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Section '{normalizedName}' created successfully.";
        return RedirectToAction(nameof(Sections));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSection(string currentSection, string name, List<int>? selectedStudentIds)
    {
        if (string.IsNullOrWhiteSpace(currentSection))
        {
            TempData["ErrorMessage"] = "Original section name is required.";
            return RedirectToAction(nameof(Sections));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["ErrorMessage"] = "Section name is required.";
            return RedirectToAction(nameof(Sections));
        }

        var normalizedCurrent = currentSection.Trim();
        var normalizedName = name.Trim();

        var existingSectionStudents = await _context.Students
            .Where(s => s.Section != null && s.Section.Trim() == normalizedCurrent)
            .ToListAsync();

        var studentsToAssign = new List<Student>();
        if (selectedStudentIds != null && selectedStudentIds.Any())
        {
            studentsToAssign = await _context.Students
                .Where(s => selectedStudentIds.Contains(s.Id))
                .ToListAsync();
        }

        foreach (var student in existingSectionStudents)
        {
            if (studentsToAssign.All(s => s.Id != student.Id))
            {
                student.Section = string.Empty;
            }
        }

        foreach (var student in studentsToAssign)
        {
            student.Section = normalizedName;
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Section '{normalizedCurrent}' updated successfully.";
        return RedirectToAction(nameof(Sections));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveStudentFromSection(int studentId, string section)
    {
        var student = await _context.Students.FindAsync(studentId);
        if (student == null)
        {
            TempData["ErrorMessage"] = "Student not found.";
            return RedirectToAction(nameof(Sections));
        }

        var normalizedSection = string.IsNullOrWhiteSpace(section) ? null : section.Trim();
        
        if (!string.IsNullOrEmpty(student.Section) && student.Section.Trim() == normalizedSection)
        {
            student.Section = string.Empty;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Student '{student.FullName}' removed from section successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Student is not in this section.";
        }

        return RedirectToAction(nameof(Sections));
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

    private async Task PopulateStudentsViewBag()
    {
        ViewBag.Departments = await _context.Departments
            .Where(d => d.IsActive)
            .OrderBy(d => d.Name)
            .ToListAsync();

        ViewBag.Batches = await _context.Batches
            .Where(b => b.IsActive)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Students(string? section)
    {
        var normalizedSection = string.IsNullOrWhiteSpace(section) ? null : section.Trim();

        var students = await _context.Students
            .Include(s => s.User)
            .Include(s => s.DepartmentRef)
            .Include(s => s.BatchRef)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        await PopulateStudentsViewBag();

        ViewBag.TotalStudents = students.Count;
        ViewBag.ActiveStudents = students.Count(s => s.IsActive);

        var sectionCounts = students
            .GroupBy(s => string.IsNullOrEmpty(s.Section) ? "" : s.Section.Trim())
            .Select(g => new { SectionName = g.Key, StudentCount = g.Count() })
            .OrderBy(x => x.SectionName)
            .ToList();

        ViewBag.Sections = sectionCounts;
        ViewBag.SelectedSection = normalizedSection;

        var filteredStudents = normalizedSection == null
            ? new List<Student>()
            : students
                .Where(s => (string.IsNullOrEmpty(s.Section) ? "" : s.Section.Trim()) == normalizedSection)
                .ToList();

        return View(filteredStudents);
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

        var department = await _context.Departments.FindAsync(model.DepartmentId);
        if (department == null)
        {
            ModelState.AddModelError("DepartmentId", "Invalid department selected.");
        }

        var batch = await _context.Batches.FindAsync(model.BatchId);
        if (batch == null)
        {
            ModelState.AddModelError("BatchId", "Invalid batch selected.");
        }

        if (!ModelState.IsValid)
        {
            var students = await _context.Students.Include(s => s.User).Include(s => s.BatchRef).OrderByDescending(s => s.CreatedAt).ToListAsync();
            await PopulateStudentsViewBag();
            ViewBag.TotalStudents = students.Count;
            ViewBag.ActiveStudents = students.Count(s => s.IsActive);
            return View("Students", students);
        }

        // Check if email already registered in Users
        var existingUser = await _context.Users.AnyAsync(u => u.Email.ToLower() == emailLower);
        if (existingUser)
        {
            ModelState.AddModelError("Email", "Email address is already registered.");
            var students = await _context.Students.Include(s => s.User).Include(s => s.BatchRef).OrderByDescending(s => s.CreatedAt).ToListAsync();
            await PopulateStudentsViewBag();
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
                DepartmentId = model.DepartmentId,
                Department = department?.Name ?? "",
                BatchId = model.BatchId,
                Batch = batch?.Name ?? "",
                StudentId = model.StudentId,
                Gender = model.Gender,

                GuardianName = model.GuardianName,
                GuardianPhone = model.GuardianPhone,
                Address = model.Address,
                Section = model.Section,
                CGPA = model.CGPA,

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
            var students = await _context.Students.Include(s => s.User).Include(s => s.BatchRef).OrderByDescending(s => s.CreatedAt).ToListAsync();
            await PopulateStudentsViewBag();
            ViewBag.TotalStudents = students.Count;
            ViewBag.ActiveStudents = students.Count(s => s.IsActive);
            return View("Students", students);
        }
    }

    // ===================== FACULTY MANAGEMENT =====================

    [HttpGet]
    public async Task<IActionResult> Faculties()
    {
        var faculties = await _context.Faculties
            .Include(f => f.User)
            .Include(f => f.DepartmentRef)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        ViewBag.Departments = await _context.Departments
            .Where(d => d.IsActive)
            .OrderBy(d => d.Name)
            .ToListAsync();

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

        var department = await _context.Departments.FindAsync(model.DepartmentId);
        if (department == null)
        {
            ModelState.AddModelError("DepartmentId", "Invalid department selected.");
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
                DepartmentId = model.DepartmentId,
                Department = department?.Name ?? "",
                Batch = model.Batch,
                FacultyId = model.FacultyId,
                Gender = model.Gender,
                Qualification = model.Qualification,
                OrganizationId = 1,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Designation = model.Designation,
                Specialization = model.Specialization,
                Address = model.Address,
                Salary = model.Salary,
                JoiningDate = model.JoiningDate,
                EmploymentType = model.EmploymentType,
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

    // ===================== Student Edit =====================

    [HttpGet]
    public async Task<IActionResult> EditStudent(int id)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null) return NotFound();

        await PopulateStudentsViewBag();

        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditStudent(Student model)
    {
        var student = await _context.Students.FindAsync(model.Id);

        if (student == null) return NotFound();

        var batch = await _context.Batches.FindAsync(model.BatchId);
        if (batch != null)
        {
            student.BatchId = model.BatchId;
            student.Batch = batch.Name;
        }
        else
        {
            student.BatchId = null;
            student.Batch = string.Empty;
        }

        student.FullName = model.FullName;
        student.Phone = model.Phone;
        student.Department = model.Department;
        student.StudentId = model.StudentId;
        student.Gender = model.Gender;
        student.OrganizationId = model.OrganizationId;
        student.IsActive = model.IsActive;
        student.GuardianName = model.GuardianName;
        student.GuardianPhone = model.GuardianPhone;
        student.Address = model.Address;
        student.Section = model.Section;
        student.CGPA = model.CGPA;

        await _context.SaveChangesAsync();

        return RedirectToAction("StudentDetails", new { id = student.Id });
    }

    // ===================== FACULTY Edit =====================
    [HttpGet]
    public async Task<IActionResult> EditFaculty(int id)
    {
        var faculty = await _context.Faculties
            .Include(f => f.User)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (faculty == null) return NotFound();

        return View(faculty);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditFaculty(Faculty model)
    {
        var faculty = await _context.Faculties.FindAsync(model.Id);

        if (faculty == null) return NotFound();

        faculty.FullName = model.FullName;
        faculty.Phone = model.Phone;
        faculty.Department = model.Department;
        faculty.Batch = model.Batch;
        faculty.FacultyId = model.FacultyId;
        faculty.Gender = model.Gender;
        faculty.Qualification = model.Qualification;
        faculty.OrganizationId = model.OrganizationId;
        faculty.IsActive = model.IsActive;
        faculty.Designation = model.Designation;
        faculty.Specialization = model.Specialization;
        faculty.Address = model.Address;
        faculty.Salary = model.Salary;
        faculty.JoiningDate = model.JoiningDate;
        faculty.EmploymentType = model.EmploymentType;

        await _context.SaveChangesAsync();

        return RedirectToAction("FacultyDetails", new { id = faculty.Id });
    }

    [HttpGet]
    public async Task<IActionResult> StudentLibrary(int id)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .Include(s => s.BookIssues)
                .ThenInclude(bi => bi.LibraryBook)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpGet]
    public async Task<IActionResult> FacultyLibrary(int id)
    {
        var faculty = await _context.Faculties
            .Include(f => f.User)
            .Include(f => f.BookIssues)
                .ThenInclude(bi => bi.LibraryBook)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (faculty == null)
        {
            return NotFound();
        }

        return View(faculty);
    }

    [HttpGet]
    public async Task<IActionResult> LibraryBooks()
    {
        var books = await _context.LibraryBooks.OrderBy(b => b.Title).ToListAsync();
        return View(books);
    }

    [HttpGet]
    public IActionResult AddBook()
    {
        return View(new LibraryBook { TotalCopies = 1, AvailableCopies = 1, IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBook(LibraryBook model)
    {
        if (model.AvailableCopies > model.TotalCopies)
            ModelState.AddModelError("AvailableCopies", "Available copies cannot exceed total copies.");

        if (!ModelState.IsValid) return View(model);

        model.CreatedAt = DateTime.UtcNow;
        _context.LibraryBooks.Add(model);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Book added successfully.";
        return RedirectToAction(nameof(LibraryBooks));
    }

    [HttpGet]
    public async Task<IActionResult> EditBook(int id)
    {
        var book = await _context.LibraryBooks.FindAsync(id);
        if (book == null) return NotFound();

        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBook(LibraryBook model)
    {
        if (model.AvailableCopies > model.TotalCopies)
            ModelState.AddModelError("AvailableCopies", "Available copies cannot exceed total copies.");

        if (!ModelState.IsValid) return View(model);

        var book = await _context.LibraryBooks.FindAsync(model.Id);
        if (book == null) return NotFound();

        book.Title = model.Title;
        book.Author = model.Author;
        book.ISBN = model.ISBN;
        book.Category = model.Category;
        book.Publisher = model.Publisher;
        book.PublishedYear = model.PublishedYear;
        book.TotalCopies = model.TotalCopies;
        book.AvailableCopies = model.AvailableCopies;
        book.IsActive = model.IsActive;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Book updated successfully.";
        return RedirectToAction(nameof(LibraryBooks));
    }

    [HttpGet]
    public async Task<IActionResult> IssueRequests()
    {
        var requests = await _context.BookIssues
            .Include(i => i.LibraryBook)
            .Include(i => i.Student)
            .Include(i => i.Faculty)
            .Where(i => i.Status == "Pending")
            .OrderByDescending(i => i.RequestDate)
            .ToListAsync();

        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveIssue(int id)
    {
        var issue = await _context.BookIssues
            .Include(i => i.LibraryBook)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (issue == null) return NotFound();

        var book = issue.LibraryBook;

        if (book == null || book.AvailableCopies <= 0)
        {
            TempData["ErrorMessage"] = "Book is not available.";
            return RedirectToAction(nameof(IssueRequests));
        }

        book.AvailableCopies -= 1;
        issue.Status = "Approved";
        issue.IssueDate = DateTime.UtcNow;
        issue.DeadlineDate = DateTime.UtcNow.AddDays(14);

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Issue request approved.";
        return RedirectToAction(nameof(IssueRequests));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectIssue(int id)
    {
        var issue = await _context.BookIssues.FindAsync(id);
        if (issue == null) return NotFound();

        issue.Status = "Rejected";
        issue.Remarks = "Rejected by admin";

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Issue request rejected.";
        return RedirectToAction(nameof(IssueRequests));
    }

    [HttpGet]
    public async Task<IActionResult> IssuedBooks()
    {
        var issued = await _context.BookIssues
            .Include(i => i.LibraryBook)
            .Include(i => i.Student)
            .Include(i => i.Faculty)
            .Where(i => i.Status == "Approved" || i.Status == "Returned")
            .OrderByDescending(i => i.IssueDate)
            .ToListAsync();

        return View(issued);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReturnBook(int id)
    {
        var issue = await _context.BookIssues
            .Include(i => i.LibraryBook)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (issue == null) return NotFound();

        issue.ReturnDate = DateTime.UtcNow;
        issue.Status = "Returned";

        if (issue.DeadlineDate.HasValue && issue.ReturnDate.Value.Date > issue.DeadlineDate.Value.Date)
        {
            int lateDays = (issue.ReturnDate.Value.Date - issue.DeadlineDate.Value.Date).Days;
            issue.Fine = lateDays * 10;
        }

        if (issue.LibraryBook != null)
        {
            issue.LibraryBook.AvailableCopies += 1;
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Book returned successfully.";
        return RedirectToAction(nameof(IssuedBooks));
    }

    [HttpGet]
    public async Task<IActionResult> AssignSubject()
    {
        ViewBag.Faculties = await _context.Faculties
            .Where(f => f.IsActive)
            .OrderBy(f => f.FullName)
            .ToListAsync();

        ViewBag.Batches = await _context.Batches
            .Where(b => b.IsActive)
            .OrderBy(b => b.Name)
            .ToListAsync();

        ViewBag.Subjects = await _context.Subjects
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();

        var mappings = await _context.FacultyStudentSubjectMappings
            .Include(x => x.Faculty)
            .Include(x => x.Student)
            .Include(x => x.Subject)
            .OrderByDescending(x => x.AssignedAt)
            .ToListAsync();

        return View(mappings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignSubject(int facultyId, int subjectId, int batchId)
    {
        if (facultyId <= 0 || subjectId <= 0 || batchId <= 0)
        {
            TempData["ErrorMessage"] = "Please select faculty, subject, and batch.";
            return RedirectToAction(nameof(AssignSubject));
        }

        var batch = await _context.Batches.FindAsync(batchId);
        if (batch == null)
        {
            TempData["ErrorMessage"] = "Selected batch is invalid.";
            return RedirectToAction(nameof(AssignSubject));
        }

        var studentsInBatch = await _context.Students
            .Where(s => s.IsActive && s.BatchId == batchId)
            .OrderBy(s => s.FullName)
            .ToListAsync();

        if (studentsInBatch == null || !studentsInBatch.Any())
        {
            TempData["ErrorMessage"] = "No active students were found in the selected batch.";
            return RedirectToAction(nameof(AssignSubject));
        }

        foreach (var student in studentsInBatch)
        {
            bool alreadyExists = await _context.FacultyStudentSubjectMappings.AnyAsync(x =>
                x.FacultyId == facultyId &&
                x.StudentId == student.Id &&
                x.SubjectId == subjectId);

            if (!alreadyExists)
            {
                _context.FacultyStudentSubjectMappings.Add(new FacultyStudentSubjectMapping
                {
                    FacultyId = facultyId,
                    StudentId = student.Id,
                    SubjectId = subjectId,
                    AssignedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Faculty assigned to batch '{batch.Name}' successfully.";
        return RedirectToAction(nameof(AssignSubject));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveSubjectMapping(int id)
    {
        var mapping = await _context.FacultyStudentSubjectMappings.FindAsync(id);

        if (mapping == null)
        {
            return NotFound();
        }

        _context.FacultyStudentSubjectMappings.Remove(mapping);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Mapping removed successfully.";
        return RedirectToAction(nameof(AssignSubject));
    }
}
