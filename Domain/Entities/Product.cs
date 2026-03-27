using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class Product
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public decimal Price { get; set; }
    
    public int QuantityInStock { get; set; }
    
    [ForeignKey(nameof(Category))]
    public int CategoryId { get; set; }
    
    [ForeignKey(nameof(Supplier))]
    public int SupplierId { get; set; }

    public Category Category { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<StockAdjustment> StockAdjustments { get; set; } = new List<StockAdjustment>();
}