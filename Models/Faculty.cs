using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace havells_portal.Models;

[Table("tblFaculty")]
public class Faculty
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User? User { get; set; }

    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(100)]
    public string Department { get; set; } = string.Empty;

    public int? DepartmentId { get; set; }

    [ForeignKey("DepartmentId")]
    public Department? DepartmentRef { get; set; }

    [StringLength(50)]
    public string FacultyId { get; set; } = string.Empty;

    [StringLength(20)]
    public string Gender { get; set; } = string.Empty;

    [StringLength(100)]
    public string Qualification { get; set; } = string.Empty;

    [Required(ErrorMessage = "Organization ID is required")]
    public int OrganizationId { get; set; }

    [StringLength(50)]
    public string Batch { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    [StringLength(100)]
    public string Designation { get; set; } = string.Empty;

    [StringLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Salary { get; set; } = 0;

    public DateTime? JoiningDate { get; set; }

    [StringLength(20)]
    public string EmploymentType { get; set; } = string.Empty;

    public ICollection<BookIssue> BookIssues { get; set; } = new List<BookIssue>();

    public ICollection<FacultyStudentSubjectMapping> FacultyStudentSubjectMappings { get; set; }
    = new List<FacultyStudentSubjectMapping>();
}

