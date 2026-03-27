namespace Domain.DTOs.SaleDTOs;
//4
public class GetSaleByDateDto
{
    public int SaleId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal TotalAmount { get; set; }
}