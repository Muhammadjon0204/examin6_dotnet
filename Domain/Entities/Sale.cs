using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace Domain.Entities;

public class Sale
{
    [Key]
    public int Id { get; set; }
    
    [ForeignKey(nameof(Product))]
    public int ProductId { get; set; }
    
    public int QuantitySold { get; set; }
    
    
    public DateTime SaleDate { get; set; }
    
    public Product Product { get; set; } = null!;
}