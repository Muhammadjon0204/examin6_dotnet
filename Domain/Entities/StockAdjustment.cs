using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class StockAdjustment
{
    [Key]
    public int Id { get; set; }
    
    [ForeignKey(nameof(Product))]
    public int ProductId { get; set; }
    
    public int AdjustmentAmount { get; set; }
   
    public string Reason { get; set; } = String.Empty;
    
    public DateTime AdjustmentDate { get; set; }
    
    public Product Product { get; set; } = null!;
}