using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace havells_portal.Models;

[Table("tblFacultyStudentSubjectMapping")]
public class FacultyStudentSubjectMapping
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int FacultyId { get; set; }

    [ForeignKey("FacultyId")]
    public Faculty? Faculty { get; set; }

    [Required]
    public int StudentId { get; set; }

    [ForeignKey("StudentId")]
    public Student? Student { get; set; }

    [Required]
    public int SubjectId { get; set; }

    [ForeignKey("SubjectId")]
    public Subject? Subject { get; set; }

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}