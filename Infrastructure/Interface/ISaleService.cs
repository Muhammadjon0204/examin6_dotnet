using Domain.Common;
using Domain.DTOs.SaleDTOs;

namespace Infrastructure.Interface;

public interface ISaleService
{
    Task<Response<List<GetSaleDto>>> GetAllAsync();
    Task<Response<GetSaleDto?>> GetByIdAsync(int id);
    Task<Response<int>> CreateAsync(AddSaleDto sale);
    Task<Response<bool>> UpdateAsync(int id, UpdateSaleDto sale);
    Task<Response<bool>> DeleteAsync(int id);


    // 4
    Task<Response<List<GetSaleByDateDto>>> GetSalesByDateAsync(DateTime fromDate, DateTime toDate);

    // 5
    Task<Response<List<GetTopSaleDto>>> GetTopProductsAsync();

    // 6
    Task<Response<List<GetDailyRevenueDto>>> GetDailyRevenueAsync();

    // 10
    Task<Response<GetDashboardStatisticsDto>> GetDashboardStatisticsAsync();

    Task<Response<List<ProductSaleHistoryDto>>> GetProductSaleHistoryAsync(int productId);
}