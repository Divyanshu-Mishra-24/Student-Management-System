using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace havells_portal.Models;

[Table("tblBookIssue")]
public class BookIssue
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int? StudentId { get; set; }
    
    [ForeignKey("StudentId")]
    public Student? Student { get; set; }

    public int? FacultyId { get; set; }
    
    [ForeignKey("FacultyId")]
    public Faculty? Faculty { get; set; }

    [Required]
    public int LibraryBookId { get; set; }
    
    [ForeignKey("LibraryBookId")]
    public LibraryBook? LibraryBook { get; set; }

    [Required]
    public DateTime IssueDate { get; set; }

    [Required]
    public DateTime DeadlineDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Issued";

    [Column(TypeName = "decimal(18,2)")]
    public decimal Fine { get; set; } = 0;
}
