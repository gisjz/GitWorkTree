using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GitWorktree.Api.Models;

public class Book
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public DateTime PublishedDate { get; set; }

    [StringLength(50)]
    public string? Genre { get; set; }

    [ForeignKey(nameof(Author))]
    public int AuthorId { get; set; }

    public Author Author { get; set; } = null!;

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
