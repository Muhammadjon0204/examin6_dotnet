namespace Domain.DTOs.AdjustmentDTOs;

public class AddStockAdjustmentDto
{
    public int ProductId { get; set; }
    public int Amount { get; set; } 
    public string Reason { get; set; } = string.Empty;
    public DateTime AdjustmentDate { get; set; } = DateTime.UtcNow;
}