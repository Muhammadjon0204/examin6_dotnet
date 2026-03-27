using Domain.Common;
using Domain.DTOs.AdjustmentDTOs;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class StockAdjustmentService(AppDbContext context, ILogger<StockAdjustmentService> logger)
    : IStockAdjustmentService
{
    public async Task<Response<List<GetStockAdjustmentDto>>> GetAllAsync()
    {
        try
        {
            var adjustments = await context.StockAdjustments
                .AsNoTracking()
                .Select(a => new GetStockAdjustmentDto
                {
                    Id = a.Id,
                    ProductName = a.Product.Name,
                    Amount = a.AdjustmentAmount,
                    Reason = a.Reason,
                    AdjustmentDate = a.AdjustmentDate
                })
                .ToListAsync();

            return Response<List<GetStockAdjustmentDto>>.Success(adjustments);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting adjustments");
            return Response<List<GetStockAdjustmentDto>>.Failure("Internal server error");
        }
    }

    public async Task<Response<int>> CreateAsync(AddStockAdjustmentDto dto)
    {
        try
        {
            var product = await context.Products.FindAsync(dto.ProductId);
            if (product == null) return Response<int>.Failure("Product not found");
            
            product.QuantityInStock += dto.Amount;

            if (product.QuantityInStock < 0)
                return Response<int>.Failure("Adjustment results in negative stock");

            var entity = new StockAdjustment
            {
                ProductId = dto.ProductId,
                AdjustmentAmount = dto.Amount,
                Reason = dto.Reason,
                AdjustmentDate = dto.AdjustmentDate
            };

            await context.StockAdjustments.AddAsync(entity);
            await context.SaveChangesAsync();

            return Response<int>.Success(entity.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating adjustment");
            return Response<int>.Failure("Internal server error");
        }
    }

    public async Task<Response<List<StockAdjustmentHistoryDto>>> GetHistoryByProductIdAsync(int productId)
    {
        try
        {
            var history = await context.StockAdjustments
                .AsNoTracking()
                .Where(a => a.ProductId == productId)
                .OrderByDescending(a => a.AdjustmentDate)
                .Select(a => new StockAdjustmentHistoryDto
                {
                    AdjustmentDate = a.AdjustmentDate,
                    Amount = a.AdjustmentAmount,
                    Reason = a.Reason
                })
                .ToListAsync();

            return Response<List<StockAdjustmentHistoryDto>>.Success(history);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting history for product {Id}", productId);
            return Response<List<StockAdjustmentHistoryDto>>.Failure("Internal server error");
        }
    }
}