using Domain.DTOs.SaleDTOs;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/sales")]
public class SalesController(ISaleService saleService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await saleService.GetAllAsync();
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await saleService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddSaleDto dto)
    {
        var result = await saleService.CreateAsync(dto);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSaleDto dto)
    {
        var result = await saleService.UpdateAsync(id, dto);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await saleService.DeleteAsync(id);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("by-date")]
    public async Task<IActionResult> GetByDate([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        var result = await saleService.GetSalesByDateAsync(fromDate, toDate);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> GetTopProducts()
    {
        var result = await saleService.GetTopProductsAsync();
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("daily-revenue")]
    public async Task<IActionResult> GetDailyRevenue()
    {
        var result = await saleService.GetDailyRevenueAsync();
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("dashboard-statistics")]
    public async Task<IActionResult> GetDashboardStats()
    {
        var result = await saleService.GetDashboardStatisticsAsync();
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("product-history/{productId:int}")]
    public async Task<IActionResult> GetProductHistory(int productId)
    {
        var result = await saleService.GetProductSaleHistoryAsync(productId);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}