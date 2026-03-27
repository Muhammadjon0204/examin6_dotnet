namespace Domain.DTOs.AdjustmentDTOs;

public class StockAdjustmentDetailDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime AdjustmentDate { get; set; }
    public int CurrentStockAfter { get; set; }
}