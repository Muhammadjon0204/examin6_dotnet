using Domain.Common;
using Domain.DTOs.AdjustmentDTOs;

namespace Infrastructure.Interface;

public interface IStockAdjustmentService
{
    Task<Response<List<GetStockAdjustmentDto>>> GetAllAsync();
    Task<Response<int>> CreateAsync(AddStockAdjustmentDto adjustment);

    Task<Response<List<StockAdjustmentHistoryDto>>> GetHistoryByProductIdAsync(int productId);
}