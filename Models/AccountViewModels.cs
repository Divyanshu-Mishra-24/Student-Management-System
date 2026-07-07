using System.ComponentModel.DataAnnotations;

namespace havells_portal.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 12, ErrorMessage = "Password must be at least 12 characters long")]
    [RegularExpression(
    @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{12,}$",
    ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Current password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 12, ErrorMessage = "New password must be at least 12 characters long")]
    [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{12,}$",
        ErrorMessage = "New password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm New Password")]
    [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class AssignAccountViewModel
{
    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required")]
    [RegularExpression("^(User|Faculty|Admin)$", ErrorMessage = "Role must be User, Faculty, or Admin")]
    public string Role { get; set; } = "User";

    [Required(ErrorMessage = "Temporary password is required")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 12, ErrorMessage = "Temporary password must be at least 12 characters long")]
    [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{12,}$",
        ErrorMessage = "Temporary password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
    [Display(Name = "Temporary Password")]
    public string TemporaryPassword { get; set; } = string.Empty;
}

public class CompleteRegistrationViewModel
{
    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone Number is required")]
    [Phone(ErrorMessage = "Invalid Phone Number")]
    [StringLength(20, ErrorMessage = "Phone Number cannot exceed 20 characters")]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department/Branch is required")]
    [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "ID (Student Roll No / Faculty ID) is required")]
    [StringLength(50, ErrorMessage = "ID cannot exceed 50 characters")]
    [Display(Name = "Student/Faculty ID")]
    public string EmployeeOrStudentId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Gender is required")]
    [StringLength(20, ErrorMessage = "Gender cannot exceed 20 characters")]
    public string Gender { get; set; } = string.Empty;
}

public class CreateStudentViewModel
{
    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Temporary password is required")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 12, ErrorMessage = "Temporary password must be at least 12 characters long")]
    [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{12,}$",
        ErrorMessage = "Temporary password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
    [Display(Name = "Temporary Password")]
    public string TemporaryPassword { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(100)]
    public string Department { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Student ID")]
    public string StudentId { get; set; } = string.Empty;

    [StringLength(20)]
    public string Gender { get; set; } = string.Empty;

    [StringLength(50)]
    public string Batch { get; set; } = string.Empty;

    [Required(ErrorMessage = "Batch is required")]
    public int BatchId { get; set; }


    [Required(ErrorMessage = "Department is required")]
    public int DepartmentId { get; set; }

    public string GuardianName { get; set; } = string.Empty;

    public string GuardianPhone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public decimal CGPA { get; set; }
}

public class CreateFacultyViewModel
{
    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Temporary password is required")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 12, ErrorMessage = "Temporary password must be at least 12 characters long")]
    [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{12,}$",
        ErrorMessage = "Temporary password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
    [Display(Name = "Temporary Password")]
    public string TemporaryPassword { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(100)]
    public string Department { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Faculty ID")]
    public string FacultyId { get; set; } = string.Empty;

    [StringLength(20)]
    public string Gender { get; set; } = string.Empty;

    [StringLength(100)]
    public string Qualification { get; set; } = string.Empty;

    [Required(ErrorMessage = "Batch is required")]
    [StringLength(50)]
    public string Batch { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department is required")]
    public int DepartmentId { get; set; }

    public string Designation { get; set; } = string.Empty;

    public string Specialization { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public decimal Salary { get; set; }

    public DateTime? JoiningDate { get; set; }

    public string EmploymentType { get; set; } = string.Empty;
}
