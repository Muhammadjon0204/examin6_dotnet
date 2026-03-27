namespace Domain.DTOs.SaleDTOs;

public class AddSaleDto
{
    public int ProductId { get; set; }
    public int QuantitySold { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
}