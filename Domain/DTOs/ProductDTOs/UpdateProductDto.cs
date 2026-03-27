using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.ProductDTOs;

public class UpdateProductDto
{
    public int Id { get; set; }

    [Required] [MaxLength(100)] public string Name { get; set; } = null!;

    [Required] [Range(0.01, 1_000_000)] public decimal Price { get; set; }

    [Range(0, 1_000_000)] public int QuantityInStock { get; set; }
    
     public int SupplierId { get; set; }
    
    public int CategoryId { get; set; }
}