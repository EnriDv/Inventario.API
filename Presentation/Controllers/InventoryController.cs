using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;


[ApiController]
[Route("api/inventory/companies/{companyCen}")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventory;

    public InventoryController(IInventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(string companyCen)
        => Ok(await _inventory.GetDashboardAsync(companyCen));

    [HttpGet("stock")]
    public async Task<IActionResult> GetStock(
        string companyCen,
        [FromQuery] string? warehouseCen = null,
        [FromQuery] string? productCen = null)
        => Ok(await _inventory.GetStockAsync(companyCen, warehouseCen, productCen));

    [HttpPost("stock/validate")]
    public async Task<IActionResult> ValidateStock(string companyCen, [FromBody] ValidateStockContractRequest request)
        => Ok(await _inventory.ValidateStockAsync(companyCen, request));

    [HttpPost("stock/consume")]
    public async Task<IActionResult> ConsumeStock(string companyCen, [FromBody] ConsumeStockContractRequest request)
    {
        var result = await _inventory.ConsumeStockAsync(companyCen, request);
        return Ok(result);
    }

    [HttpPost("stock/increase")]
    public async Task<IActionResult> IncreaseStock(string companyCen, [FromBody] IncreaseStockContractRequest request)
    {
        await _inventory.IncreaseStockAsync(companyCen, request);
        return Ok(new { message = "Stock incrementado exitosamente" });
    }

    [HttpPost("stock/adjustments")]
    public async Task<IActionResult> AdjustStock(string companyCen, [FromBody] InventoryAdjustmentContractRequest request)
    {
        var result = await _inventory.CreateStockAdjustmentAsync(companyCen, request);
        return CreatedAtAction(nameof(GetStock), new { companyCen }, result);
    }
}