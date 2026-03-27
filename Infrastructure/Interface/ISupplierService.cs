using Domain.Common;
using Domain.DTOs.CategoryDTOs;
using Domain.DTOs.SupplierDTOs;

namespace Infrastructure.Interface;

public interface ISupplierService
{
    Task<Response<List<GetSupplierDto>>> GetAllAsync();
    Task<Response<GetSupplierDto?>> GetByIdAsync(int id);
    Task<Response<int>> CreateAsync(AddSupplierDto category);
    Task<Response<bool>> UpdateAsync(int id, UpdateSupplierDto category);
    Task<Response<bool>> DeleteAsync(int id);
    Task<Response<List<GetSupplierWithProducts>>> GetAllWithProductsAsync();
}