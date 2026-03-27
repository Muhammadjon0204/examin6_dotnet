namespace Domain.DTOs.SaleDTOs;

public class GetSaleDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public DateTime SaleDate { get; set; }
}