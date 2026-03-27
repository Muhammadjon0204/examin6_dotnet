namespace Domain.DTOs.SaleDTOs;

public class GetDashboardStatisticsDto
{
    public int TotalProducts { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalSalesCount { get; set; }
}