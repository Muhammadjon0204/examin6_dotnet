using Domain.DTOs.SaleDTOs;
using Domain.DTOs.AdjustmentDTOs;

namespace Domain.DTOs.ProductDTOs;

public class ProductDetailDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int QuantityInStock { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierPhone { get; set; } = string.Empty;
    
    public List<ProductSaleHistoryDto> Sales { get; set; } = new();
    public List<StockAdjustmentHistoryDto> Adjustments { get; set; } = new();
}