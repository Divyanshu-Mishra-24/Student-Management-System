using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace havells_portal.Models;

[Table("tblAttendance")]
public class Attendance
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

    [Required]
    [Column(TypeName = "date")]
    public DateTime AttendanceDate { get; set; }

    public bool IsPresent { get; set; }

    public DateTime MarkedAt { get; set; } = DateTime.UtcNow;
}