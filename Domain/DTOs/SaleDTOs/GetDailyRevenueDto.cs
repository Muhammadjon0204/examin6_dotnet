namespace Domain.DTOs.SaleDTOs;

public class GetDailyRevenueDto
{
    public string Date { get; set; } = string.Empty; 
    public decimal Revenue { get; set; }
}