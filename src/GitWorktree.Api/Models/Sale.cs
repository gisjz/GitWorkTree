using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GitWorktree.Api.Models;

public class Sale
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(Book))]
    public int BookId { get; set; }

    public Book Book { get; set; } = null!;

    public DateTime SaleDate { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [StringLength(100)]
    public string? CustomerName { get; set; }
}
