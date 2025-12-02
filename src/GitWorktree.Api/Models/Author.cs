using System.ComponentModel.DataAnnotations;

namespace GitWorktree.Api.Models;

public class Author
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Country { get; set; }

    public DateTime? BirthDate { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
