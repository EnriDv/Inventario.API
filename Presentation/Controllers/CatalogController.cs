using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

/// <summary>
/// InventoryCatalogContract — Parte del contrato público v1
/// Incluye: categorías, unidades de medida, bodegas, dashboard, sellable-products
/// Base: /api/inventory/companies/{companyCen}
/// </summary>
[ApiController]
[Route("api/inventory/companies/{companyCen}")]
public class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalog;
    private readonly IInventoryService _inventory;

    public CatalogController(ICatalogService catalog, IInventoryService inventory)
    {
        _catalog = catalog;
        _inventory = inventory;
    }

    // ── DASHBOARD ────────────────────────────────
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(string companyCen)
        => Ok(await _inventory.GetDashboardAsync(companyCen));

    // ── CATEGORIES ────────────────────────────────
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories(string companyCen)
        => Ok(await _catalog.GetCategoriesAsync(companyCen));

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory(string companyCen, [FromBody] CreateCategoryContractRequest request)
    {
        var result = await _catalog.CreateCategoryAsync(companyCen, request);
        return CreatedAtAction(nameof(GetCategories), new { companyCen }, result);
    }

    [HttpPut("categories/{categoryCen}")]
    public async Task<IActionResult> UpdateCategory(string companyCen, string categoryCen, [FromBody] CreateCategoryContractRequest request)
        => Ok(await _catalog.UpdateCategoryAsync(companyCen, categoryCen, request));

    // ── UNITS ─────────────────────────────────────
    [HttpGet("units")]
    public async Task<IActionResult> GetUnits(string companyCen)
        => Ok(await _catalog.GetUnitsAsync(companyCen));

    [HttpPost("units")]
    public async Task<IActionResult> CreateUnit(string companyCen, [FromBody] CreateUnitContractRequest request)
    {
        var result = await _catalog.CreateUnitAsync(companyCen, request);
        return CreatedAtAction(nameof(GetUnits), new { companyCen }, result);
    }

    [HttpPut("units/{unitCen}")]
    public async Task<IActionResult> UpdateUnit(string companyCen, string unitCen, [FromBody] CreateUnitContractRequest request)
        => Ok(await _catalog.UpdateUnitAsync(companyCen, unitCen, request));

    // ── WAREHOUSES ────────────────────────────────
    [HttpGet("warehouses")]
    public async Task<IActionResult> GetWarehouses(string companyCen)
        => Ok(await _catalog.GetWarehousesAsync(companyCen));

    [HttpPost("warehouses")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> CreateWarehouse(string companyCen, [FromBody] CreateWarehouseContractRequest request)
    {
        var result = await _catalog.CreateWarehouseAsync(companyCen, request);
        return CreatedAtAction(nameof(GetWarehouses), new { companyCen }, result);
    }

    // ── SELLABLE PRODUCTS ─────────────────────────
    [HttpGet("sellable-products")]
    public async Task<IActionResult> GetSellableProducts(
        string companyCen,
        [FromQuery] string? search = null,
        [FromQuery] string? categoryCen = null,
        [FromQuery] string? warehouseCen = null,
        [FromQuery] bool onlyAvailable = true)
        => Ok(await _catalog.GetSellableProductsAsync(companyCen, search, categoryCen, warehouseCen, onlyAvailable));
}