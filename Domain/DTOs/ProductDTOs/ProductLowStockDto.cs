namespace Domain.DTOs.ProductDTOs;

public class ProductLowStockDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int QuantityInStock { get; set; }
}