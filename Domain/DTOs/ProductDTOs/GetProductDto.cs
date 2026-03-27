namespace Domain.DTOs.ProductDTOs;

public class GetProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int QuantityInStock { get; set; }
    public string CategoryName { get; set; } = null!;
}