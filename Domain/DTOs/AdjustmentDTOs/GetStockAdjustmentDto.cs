namespace Domain.DTOs.AdjustmentDTOs;

public class GetStockAdjustmentDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime AdjustmentDate { get; set; }
}