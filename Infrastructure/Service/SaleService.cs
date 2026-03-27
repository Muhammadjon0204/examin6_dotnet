using Domain.Common;
using Domain.Entities;
using Domain.DTOs.SaleDTOs;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class SaleService(AppDbContext context, ILogger<SaleService> logger) : ISaleService
{
    public async Task<Response<List<GetSaleDto>>> GetAllAsync()
    {
        try
        {
            var sales = await context.Sales
                .AsNoTracking()
                .Select(s => new GetSaleDto
                {
                    Id = s.Id,
                    ProductName = s.Product.Name,
                    QuantitySold = s.QuantitySold,
                    SaleDate = s.SaleDate
                })
                .ToListAsync();

            return Response<List<GetSaleDto>>.Success(sales);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting all sales");
            return Response<List<GetSaleDto>>.Failure("Internal server error");
        }
    }

    public async Task<Response<GetSaleDto?>> GetByIdAsync(int id)
    {
        try
        {
            var sale = await context.Sales
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new GetSaleDto
                {
                    Id = s.Id,
                    ProductName = s.Product.Name,
                    QuantitySold = s.QuantitySold,
                    SaleDate = s.SaleDate
                })
                .FirstOrDefaultAsync();

            if (sale == null) return Response<GetSaleDto?>.Failure("Sale not found");
            return Response<GetSaleDto?>.Success(sale);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting sale {Id}", id);
            return Response<GetSaleDto?>.Failure("Internal server error");
        }
    }

    public async Task<Response<int>> CreateAsync(AddSaleDto dto)
    {
        try
        {
            var product = await context.Products.FindAsync(dto.ProductId);
            if (product == null) return Response<int>.Failure("Product not found");

            if (product.QuantityInStock < dto.QuantitySold)
                return Response<int>.Failure($"Insufficient stock. Available: {product.QuantityInStock}");

            product.QuantityInStock -= dto.QuantitySold;

            var entity = new Sale
            {
                ProductId = dto.ProductId,
                QuantitySold = dto.QuantitySold,
                SaleDate = dto.SaleDate
            };

            await context.Sales.AddAsync(entity);
            await context.SaveChangesAsync();

            return Response<int>.Success(entity.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating sale");
            return Response<int>.Failure("Internal server error");
        }
    }

    public async Task<Response<bool>> UpdateAsync(int id, UpdateSaleDto dto)
    {
        try
        {
            var sale = await context.Sales.Include(s => s.Product).FirstOrDefaultAsync(s => s.Id == id);
            if (sale == null) return Response<bool>.Failure("Sale not found");

            var product = await context.Products.FindAsync(dto.ProductId);
            if (product == null) return Response<bool>.Failure("Target product not found");

            sale.Product.QuantityInStock += sale.QuantitySold;

            if (product.QuantityInStock < dto.QuantitySold)
            {
                sale.Product.QuantityInStock -= sale.QuantitySold;
                return Response<bool>.Failure("Insufficient stock for update");
            }

            product.QuantityInStock -= dto.QuantitySold;

            sale.ProductId = dto.ProductId;
            sale.QuantitySold = dto.QuantitySold;
            sale.SaleDate = dto.SaleDate;

            await context.SaveChangesAsync();
            return Response<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating sale {Id}", id);
            return Response<bool>.Failure("Internal server error");
        }
    }

    public async Task<Response<bool>> DeleteAsync(int id)
    {
        try
        {
            var sale = await context.Sales.Include(s => s.Product).FirstOrDefaultAsync(s => s.Id == id);
            if (sale == null) return Response<bool>.Failure("Sale not found");

            sale.Product.QuantityInStock += sale.QuantitySold;

            context.Sales.Remove(sale);
            await context.SaveChangesAsync();
            return Response<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting sale {Id}", id);
            return Response<bool>.Failure("Internal server error");
        }
    }

    public async Task<Response<List<GetSaleByDateDto>>> GetSalesByDateAsync(DateTime fromDate, DateTime toDate)
    {
        try
        {
            var result = await context.Sales
                .AsNoTracking()
                .Where(s => s.SaleDate >= fromDate && s.SaleDate <= toDate)
                .Select(s => new GetSaleByDateDto
                {
                    SaleId = s.Id,
                    ProductName = s.Product.Name,
                    QuantitySold = s.QuantitySold,
                    SaleDate = s.SaleDate
                })
                .ToListAsync();

            return Response<List<GetSaleByDateDto>>.Success(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error filtering sales by date");
            return Response<List<GetSaleByDateDto>>.Failure("Internal server error");
        }
    }

    public async Task<Response<List<GetTopSaleDto>>> GetTopProductsAsync()
    {
        try
        {
            var top = await context.Sales
                .GroupBy(s => s.Product.Name)
                .Select(g => new GetTopSaleDto
                {
                    ProductName = g.Key,
                    TotalSold = g.Sum(s => s.QuantitySold)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(5)
                .ToListAsync();

            return Response<List<GetTopSaleDto>>.Success(top);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting top products");
            return Response<List<GetTopSaleDto>>.Failure("Internal server error");
        }
    }

    public async Task<Response<List<GetDailyRevenueDto>>> GetDailyRevenueAsync()
    {
        try
        {
            var lastWeek = DateTime.UtcNow.Date.AddDays(-7);
            var revenue = await context.Sales
                .Where(s => s.SaleDate >= lastWeek)
                .GroupBy(s => s.SaleDate.Date)
                .Select(g => new GetDailyRevenueDto
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    Revenue = g.Sum(s => s.QuantitySold * s.Product.Price)
                })
                .OrderBy(r => r.Date)
                .ToListAsync();

            return Response<List<GetDailyRevenueDto>>.Success(revenue);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error calculating daily revenue");
            return Response<List<GetDailyRevenueDto>>.Failure("Internal server error");
        }
    }

    public async Task<Response<GetDashboardStatisticsDto>> GetDashboardStatisticsAsync()
    {
        try
        {
            var stats = new GetDashboardStatisticsDto
            {
                TotalProducts = await context.Products.CountAsync(),
                TotalSalesCount = await context.Sales.CountAsync(),
                TotalRevenue = await context.Sales.SumAsync(s => s.QuantitySold * s.Product.Price)
            };

            return Response<GetDashboardStatisticsDto>.Success(stats);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error loading dashboard statistics");
            return Response<GetDashboardStatisticsDto>.Failure("Internal server error");
        }
    }

    public async Task<Response<List<ProductSaleHistoryDto>>> GetProductSaleHistoryAsync(int productId)
    {
        try
        {
            var history = await context.Sales
                .AsNoTracking()
                .Where(s => s.ProductId == productId)
                .Select(s => new ProductSaleHistoryDto
                {
                    Quantity = s.QuantitySold,
                    Date = s.SaleDate
                })
                .ToListAsync();

            return Response<List<ProductSaleHistoryDto>>.Success(history);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting product history {Id}", productId);
            return Response<List<ProductSaleHistoryDto>>.Failure("Internal server error");
        }
    }
}