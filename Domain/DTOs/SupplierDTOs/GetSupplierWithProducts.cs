namespace Domain.DTOs.SupplierDTOs;

public class GetSupplierWithProducts
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierPhone { get; set; } = string.Empty;
    public List<string> Products { get; set; } = new();
}