using Domain.Common;
using Domain.Entities;
using Domain.DTOs.SupplierDTOs;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class SupplierService(AppDbContext context, ILogger<SupplierService> logger) : ISupplierService
{
    public async Task<Response<List<GetSupplierDto>>> GetAllAsync()
    {
        try
        {
            var suppliers = await context.Suppliers
                .AsNoTracking()
                .Select(s => new GetSupplierDto
                {
                    Id = s.Id,
                    SupplierName = s.Name,
                    SupplierPhone = s.Phone
                })
                .ToListAsync();

            return Response<List<GetSupplierDto>>.Success(suppliers);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting all suppliers");
            return Response<List<GetSupplierDto>>.Failure("Internal server error");
        }
    }

    public async Task<Response<GetSupplierDto?>> GetByIdAsync(int id)
    {
        try
        {
            var supplier = await context.Suppliers
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new GetSupplierDto
                {
                    Id = s.Id,
                    SupplierName = s.Name,
                    SupplierPhone = s.Phone
                })
                .FirstOrDefaultAsync();

            if (supplier == null) return Response<GetSupplierDto?>.Failure("Supplier not found");

            return Response<GetSupplierDto?>.Success(supplier);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting supplier by id {Id}", id);
            return Response<GetSupplierDto?>.Failure("Internal server error");
        }
    }

    public async Task<Response<int>> CreateAsync(AddSupplierDto supplier)
    {
        try
        {
            var nameExists = await context.Suppliers.AnyAsync(s => s.Name.ToLower() == supplier.SupplierName.ToLower());
            if (nameExists) return Response<int>.Failure("Supplier with this name already exists");

            var entity = new Supplier
            {
                Name = supplier.SupplierName,
                Phone = supplier.SupplierPhone
            };

            await context.Suppliers.AddAsync(entity);
            await context.SaveChangesAsync();

            return Response<int>.Success(entity.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating supplier");
            return Response<int>.Failure("Internal server error");
        }
    }

    public async Task<Response<bool>> UpdateAsync(int id, UpdateSupplierDto supplier)
    {
        try
        {
            var entity = await context.Suppliers.FindAsync(id);
            if (entity == null) return Response<bool>.Failure("Supplier not found");

            if (entity.Name.ToLower() != supplier.SupplierName.ToLower())
            {
                var nameExists = await context.Suppliers.AnyAsync(s =>
                    s.Name.ToLower() == supplier.SupplierName.ToLower() && s.Id != id);
                if (nameExists) return Response<bool>.Failure("Another supplier with this name already exists");
            }

            entity.Name = supplier.SupplierName;
            entity.Phone = supplier.SupplierPhone;

            await context.SaveChangesAsync();
            return Response<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating supplier {Id}", id);
            return Response<bool>.Failure("Internal server error");
        }
    }

    public async Task<Response<bool>> DeleteAsync(int id)
    {
        try
        {
            var entity = await context.Suppliers.FindAsync(id);
            if (entity == null) return Response<bool>.Failure("Supplier not found");

            var hasProducts = await context.Products.AnyAsync(p => p.SupplierId == id);
            if (hasProducts) return Response<bool>.Failure("Cannot delete supplier with linked products");

            context.Suppliers.Remove(entity);
            await context.SaveChangesAsync();
            return Response<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting supplier {Id}", id);
            return Response<bool>.Failure("Internal server error");
        }
    }

    public async Task<Response<List<GetSupplierWithProducts>>> GetAllWithProductsAsync()
    {
        try
        {
            var result = await context.Suppliers
                .AsNoTracking()
                .Select(s => new GetSupplierWithProducts
                {
                    SupplierId = s.Id,
                    SupplierName = s.Name,
                    Products = s.Products.Select(p => p.Name).ToList()
                })
                .ToListAsync();

            return Response<List<GetSupplierWithProducts>>.Success(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting suppliers with products");
            return Response<List<GetSupplierWithProducts>>.Failure("Internal server error");
        }
    }
}