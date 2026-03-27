using Domain.Common;
using Domain.DTOs.CategoryDTOs;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface ICategoryService
{
    Task<Response<List<GetCategoryDto>>> GetAllAsync();
    Task<Response<GetCategoryDto?>> GetByIdAsync(int id);
    Task<Response<int>> CreateAsync(AddCategoryDto category);
    Task<Response<bool>> UpdateAsync(int id, UpdateCategoryDto category);
    Task<Response<bool>> DeleteAsync(int id);
    Task<Response<List<GetCategoryWithProductsDto>>> GetAllWithProductsAsync();
}