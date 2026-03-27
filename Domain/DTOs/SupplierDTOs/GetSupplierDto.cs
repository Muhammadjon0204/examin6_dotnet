namespace Domain.DTOs.SupplierDTOs;

public class GetSupplierDto
{
    public int Id { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierPhone { get; set; } = string.Empty;
}