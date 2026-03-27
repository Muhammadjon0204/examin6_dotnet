using Domain.Common;
using Domain.DTOs;
using Domain.DTOs.ProductDTOs;

namespace Infrastructure.Interface;

public interface IProductService
{
    Task<Response<List<GetProductDto>>> GetAllAsync(ProductFilter filter);
    Task<Response<GetProductDto?>> GetByIdAsync(int id);
    Task<Response<int>> CreateAsync(AddProductDto product);
    Task<Response<bool>> UpdateAsync(int id, UpdateProductDto product);
    Task<Response<bool>> DeleteAsync(int id);

    Task<Response<ProductDetailDto?>> GetProductDetailAsync(int id);
    
    Task<Response<ProductDetailDto?>> GetProductDetailsAsync(int id);

    Task<Response<List<ProductLowStockDto>>> GetLowStockAsync();

    Task<Response<ProductStatisticsDto>> GetStatisticsAsync();
}