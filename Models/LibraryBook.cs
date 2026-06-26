using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace havells_portal.Models;

[Table("tblLibraryBook")]
public class LibraryBook
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string ISBN { get; set; } = string.Empty;

    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [StringLength(150)]
    public string Publisher { get; set; } = string.Empty;

    public int? PublishedYear { get; set; }

    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }

    [NotMapped]
    public int IssuedCopies => TotalCopies - AvailableCopies;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BookIssue> BookIssues { get; set; } = new List<BookIssue>();
}