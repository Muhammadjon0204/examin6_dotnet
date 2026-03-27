using Domain.Common;
using Domain.DTOs.CategoryDTOs;
using Domain.DTOs.ProductDTOs;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class CategoryService(AppDbContext context, ILogger<CategoryService> logger) : ICategoryService
{
    public async Task<Response<List<GetCategoryDto>>> GetAllAsync()
    {
        try
        {
            var dtos = await context.Categories
                .AsNoTracking()
                .Select(c => new GetCategoryDto
                {
                    CategoryId = c.Id,
                    CategoryName = c.Name
                })
                .ToListAsync();

            return Response<List<GetCategoryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting all categories");
            return Response<List<GetCategoryDto>>.Failure("Ended with error");
        }
    }

    public async Task<Response<GetCategoryDto?>> GetByIdAsync(int id)
    {
        try
        {
            var dto = await context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new GetCategoryDto
                {
                    CategoryId = c.Id,
                    CategoryName = c.Name
                })
                .FirstOrDefaultAsync();

            if (dto == null)
            {
                logger.LogWarning("Category with id {Id} not found", id);
                return Response<GetCategoryDto?>.Failure($"Category with id {id} not found");
            }

            return Response<GetCategoryDto?>.Success(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting category by id {Id}", id);
            return Response<GetCategoryDto?>.Failure("Ended with error");
        }
    }

    public async Task<Response<int>> CreateAsync(AddCategoryDto category)
    {
        try
        {
            var exist = await context.Categories.AnyAsync(c => c.Name == category.Name);
            if (exist)
            {
                logger.LogWarning("Attempt to create duplicate category name: {Name}", category.Name);
                return Response<int>.Failure($"Category with name {category.Name} already exists");
            }

            var entity = new Category
            {
                Name = category.Name
            };

            await context.Categories.AddAsync(entity);
            await context.SaveChangesAsync();

            logger.LogInformation("Category {Name} created with id {Id}", entity.Name, entity.Id);
            return Response<int>.Success(entity.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while creating category {Name}", category.Name);
            return Response<int>.Failure("Ended with error");
        }
    }

    public async Task<Response<bool>> UpdateAsync(int id, UpdateCategoryDto category)
    {
        try
        {
            var entity = await context.Categories.FindAsync(id);
            if (entity == null)
            {
                logger.LogWarning("Update failed: Category with id {Id} not found", id);
                return Response<bool>.Failure($"Category with id {id} not found");
            }

            var nameExists = await context.Categories
                .AnyAsync(c => c.Name == category.Name && c.Id != id);

            if (nameExists)
            {
                logger.LogWarning("Update failed: Category name {Name} already exists for another id", category.Name);
                return Response<bool>.Failure($"Category with name {category.Name} already exists");
            }

            entity.Name = category.Name;

            await context.SaveChangesAsync();
            logger.LogInformation("Category id {Id} successfully updated to {Name}", id, entity.Name);
            return Response<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while updating category id {Id}", id);
            return Response<bool>.Failure("Ended with error");
        }
    }

    public async Task<Response<bool>> DeleteAsync(int id)
    {
        try
        {
            var entity = await context.Categories.FindAsync(id);
            if (entity == null)
            {
                logger.LogWarning("Delete failed: Category with id {Id} not found", id);
                return Response<bool>.Failure($"Category with id {id} not found");
            }

            context.Categories.Remove(entity);
            await context.SaveChangesAsync();

            logger.LogInformation("Category with id {Id} was deleted", id);
            return Response<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while deleting category id {Id}", id);
            return Response<bool>.Failure("Ended with error");
        }
    }

    public async Task<Response<List<GetCategoryWithProductsDto>>> GetAllWithProductsAsync()
    {
        try
        {
            var dtos = await context.Categories
                .AsNoTracking()
                .Select(c => new GetCategoryWithProductsDto
                {
                    CategoryId = c.Id,
                    CategoryName = c.Name,
                    Products = c.Products.Select(p => new GetProductWithCategoryDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price
                    }).ToList()
                })
                .ToListAsync();

            return Response<List<GetCategoryWithProductsDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting all categories with products");
            return Response<List<GetCategoryWithProductsDto>>.Failure("Ended with error");
        }
    }
}