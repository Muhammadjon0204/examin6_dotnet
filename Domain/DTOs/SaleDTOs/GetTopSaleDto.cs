namespace Domain.DTOs.SaleDTOs;
//5
public class GetTopSaleDto
{
    public string ProductName { get; set; } = string.Empty;
    public int TotalSold { get; set; }
}