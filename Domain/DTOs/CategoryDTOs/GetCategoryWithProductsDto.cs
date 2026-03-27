using Domain.DTOs.ProductDTOs;
using Domain.Entities;

namespace Domain.DTOs.CategoryDTOs;

public class GetCategoryWithProductsDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = String.Empty;
    public List<GetProductWithCategoryDto> Products { get; set; } = new();
}