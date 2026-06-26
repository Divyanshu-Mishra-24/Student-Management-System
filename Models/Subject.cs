using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace havells_portal.Models;

[Table("tblSubject")]
public class Subject
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(30)]
    public string Code { get; set; } = string.Empty;

    public int? DepartmentId { get; set; }

    [ForeignKey("DepartmentId")]
    public Department? Department { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<FacultyStudentSubjectMapping> FacultyStudentSubjectMappings { get; set; }
        = new List<FacultyStudentSubjectMapping>();
}