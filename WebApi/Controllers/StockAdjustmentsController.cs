using Domain.DTOs.AdjustmentDTOs;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/stock-adjustments")]
public class StockAdjustmentsController(IStockAdjustmentService adjustmentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await adjustmentService.GetAllAsync();
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddStockAdjustmentDto dto)
    {
        var result = await adjustmentService.CreateAsync(dto);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] int productId)
    {
        var result = await adjustmentService.GetHistoryByProductIdAsync(productId);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}