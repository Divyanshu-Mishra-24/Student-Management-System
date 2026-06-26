using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace havells_portal.Models;

[Table("tblBookIssue")]
public class BookIssue
{
    [Key]
    public int Id { get; set; }

    public int? StudentId { get; set; }
    public Student? Student { get; set; }

    public int? FacultyId { get; set; }
    public Faculty? Faculty { get; set; }

    [Required]
    public int LibraryBookId { get; set; }
    public LibraryBook? LibraryBook { get; set; }

    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    public DateTime? IssueDate { get; set; }
    public DateTime? DeadlineDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public string Status { get; set; } = "Pending";
    // Pending, Approved, Rejected, Returned

    [Column(TypeName = "decimal(18,2)")]
    public decimal Fine { get; set; } = 0;

    public string? Remarks { get; set; }
}