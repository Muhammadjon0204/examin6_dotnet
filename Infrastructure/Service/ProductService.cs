using Domain.Common;
using Domain.DTOs;
using Domain.DTOs.AdjustmentDTOs;
using Domain.Entities;
using Domain.DTOs.ProductDTOs;
using Domain.DTOs.SaleDTOs;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class ProductService(AppDbContext context, ILogger<ProductService> logger) : IProductService
{
    public async Task<Response<List<GetProductDto>>> GetAllAsync(ProductFilter filter)
    {
        try
        {
            var query = context.Products.AsNoTracking().AsQueryable();

            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == filter.CategoryId);
            }

            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= filter.MinPrice);
            }

            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= filter.MaxPrice);
            }
            
            var products = await query
                .OrderBy(p => p.Id)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(p => new GetProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    QuantityInStock = p.QuantityInStock,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();

            return Response<List<GetProductDto>>.Success(products);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error filtering products");
            return Response<List<GetProductDto>>.Failure("Internal server error");
        }
    }

    public async Task<Response<GetProductDto?>> GetByIdAsync(int id)
    {
        try
        {
            var product = await context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new GetProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    QuantityInStock = p.QuantityInStock,
                    CategoryName = p.Category.Name
                })
                .FirstOrDefaultAsync();

            if (product == null) return Response<GetProductDto?>.Failure("Product not found");

            return Response<GetProductDto?>.Success(product);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting product by id {Id}", id);
            return Response<GetProductDto?>.Failure("Internal server error");
        }
    }

    public async Task<Response<int>> CreateAsync(AddProductDto product)
    {
        try
        {
            var categoryExists = await context.Categories.AnyAsync(c => c.Id == product.CategoryId);
            if (!categoryExists) return Response<int>.Failure("Invalid CategoryId");

            var supplierExists = await context.Suppliers.AnyAsync(s => s.Id == product.SupplierId);
            if (!supplierExists) return Response<int>.Failure("Invalid SupplierId");

            var entity = new Product
            {
                Name = product.Name,
                Price = product.Price,
                QuantityInStock = product.QuantityInStock,
                CategoryId = product.CategoryId,
                SupplierId = product.SupplierId
            };

            await context.Products.AddAsync(entity);
            await context.SaveChangesAsync();

            return Response<int>.Success(entity.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating product");
            return Response<int>.Failure("Internal server error");
        }
    }

    public async Task<Response<bool>> UpdateAsync(int id, UpdateProductDto product)
    {
        try
        {
            var entity = await context.Products.FindAsync(id);
            if (entity == null) return Response<bool>.Failure("Product not found");

            var categoryExists = await context.Categories.AnyAsync(c => c.Id == product.CategoryId);
            if (!categoryExists) return Response<bool>.Failure("Invalid CategoryId");

            var supplierExists = await context.Suppliers.AnyAsync(s => s.Id == product.SupplierId);
            if (!supplierExists) return Response<bool>.Failure("Invalid SupplierId");

            entity.Name = product.Name;
            entity.Price = product.Price;
            entity.QuantityInStock = product.QuantityInStock;
            entity.CategoryId = product.CategoryId;
            entity.SupplierId = product.SupplierId;

            await context.SaveChangesAsync();
            return Response<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating product {Id}", id);
            return Response<bool>.Failure("Internal server error");
        }
    }

    public async Task<Response<bool>> DeleteAsync(int id)
    {
        try
        {
            var entity = await context.Products.FindAsync(id);
            if (entity == null) return Response<bool>.Failure("Product not found");

            context.Products.Remove(entity);
            await context.SaveChangesAsync();
            return Response<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting product {Id}", id);
            return Response<bool>.Failure("Internal server error");
        }
    }

    public async Task<Response<ProductDetailDto?>> GetProductDetailAsync(int id)
    {
        try
        {
            var detail = await context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProductDetailDto
                {
                    Id = p.Id,
                    ProductName = p.Name,
                    SupplierName = p.Supplier.Name,
                    SupplierPhone = p.Supplier.Phone
                })
                .FirstOrDefaultAsync();

            if (detail == null) return Response<ProductDetailDto?>.Failure("Product details not found");

            return Response<ProductDetailDto?>.Success(detail);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting product details {Id}", id);
            return Response<ProductDetailDto?>.Failure("Internal server error");
        }
    }

    public async Task<Response<List<ProductLowStockDto>>> GetLowStockAsync()
    {
        try
        {
            var lowStock = await context.Products
                .AsNoTracking()
                .Where(p => p.QuantityInStock < 5)
                .Select(p => new ProductLowStockDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    QuantityInStock = p.QuantityInStock
                })
                .ToListAsync();

            return Response<List<ProductLowStockDto>>.Success(lowStock);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting low stock products");
            return Response<List<ProductLowStockDto>>.Failure("Internal server error");
        }
    }

    public async Task<Response<ProductStatisticsDto>> GetStatisticsAsync()
    {
        try
        {
            int totalProducts = await context.Products.AsNoTracking().CountAsync();

            decimal averagePrice = totalProducts > 0
                ? await context.Products.AverageAsync(p => p.Price)
                : 0;

            int totalSold = await context.Sales.SumAsync(s => (int?)s.QuantitySold) ?? 0;

            var stats = new ProductStatisticsDto
            {
                TotalProducts = totalProducts,
                AveragePrice = averagePrice,
                TotalSold = totalSold
            };

            return Response<ProductStatisticsDto>.Success(stats);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetStatisticsAsync: {Message}", ex.Message);
            return Response<ProductStatisticsDto>.Failure("Internal server error");
        }
    }

    public async Task<Response<ProductDetailDto?>> GetProductDetailsAsync(int id)
    {
        try
        {
            var product = await context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProductDetailDto
                {
                    Id = p.Id,
                    ProductName = p.Name,
                    Price = p.Price,
                    QuantityInStock = p.QuantityInStock,
                    CategoryName = p.Category.Name,
                    SupplierName = p.Supplier.Name,
                    SupplierPhone = p.Supplier.Phone,

                    Sales = p.Sales
                        .OrderByDescending(s => s.SaleDate)
                        .Select(s => new ProductSaleHistoryDto
                        {
                            Quantity = s.QuantitySold,
                            Date = s.SaleDate
                        }).ToList(),

                    Adjustments = p.StockAdjustments
                        .OrderByDescending(a => a.AdjustmentDate)
                        .Select(a => new StockAdjustmentHistoryDto
                        {
                            Amount = a.AdjustmentAmount,
                            AdjustmentDate = a.AdjustmentDate,
                            Reason = a.Reason
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return Response<ProductDetailDto?>.Failure("Product not found");

            return Response<ProductDetailDto?>.Success(product);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching full details for product {Id}", id);
            return Response<ProductDetailDto?>.Failure("Internal server error");
        }
    }
}