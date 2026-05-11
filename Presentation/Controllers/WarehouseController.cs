using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

/// <summary>
/// Endpoint INTERNO de administración. NO es parte del contrato público.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(IgnoreApi = true)]
public class WarehouseController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public WarehouseController(ICatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetWarehouses(int companyId) => 
        Ok(await _catalog.GetWarehousesAsync(companyId));

    [HttpPost("company/{companyId}")]
    public async Task<IActionResult> CreateWarehouse(int companyId, [FromBody] CreateWarehouseRequest request) => 
        Ok(await _catalog.CreateWarehouseAsync(companyId, request));
}