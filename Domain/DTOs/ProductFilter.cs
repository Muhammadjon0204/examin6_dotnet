namespace Domain.DTOs;

public class ProductFilter : PaginationFilter
{
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}