using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

/// <summary>
/// InventoryProductsContract + InventoryStockContract + InventoryDocumentsContract
/// Parte del contrato público v1
/// Base: /api/inventory/companies/{companyCen}
/// </summary>
[ApiController]
[Route("api/inventory/companies/{companyCen}")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventory;
    private readonly ICatalogService _catalog;

    public InventoryController(IInventoryService inventory, ICatalogService catalog)
    {
        _inventory = inventory;
        _catalog = catalog;
    }

    // ════════════════════════════════════════
    // PRODUCTS — InventoryProductsContract
    // ════════════════════════════════════════

    [HttpGet("products")]
    public async Task<IActionResult> GetProducts(
        string companyCen,
        [FromQuery] string? search = null,
        [FromQuery] string? categoryCen = null,
        [FromQuery] string? status = null)
        => Ok(await _catalog.GetProductsAsync(companyCen, search, categoryCen, status));

    [HttpGet("products/lookup")]
    public async Task<IActionResult> GetProductLookup(
        string companyCen,
        [FromQuery] string? search = null)
        => Ok(await _catalog.GetProductLookupAsync(companyCen, search));

    [HttpGet("products/{productCen}")]
    public async Task<IActionResult> GetProduct(string companyCen, string productCen)
    {
        var product = await _catalog.GetProductByCenAsync(companyCen, productCen);
        return product == null ? NotFound() : Ok(product);
    }

    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct(string companyCen, [FromBody] CreateProductContractRequest request)
    {
        var result = await _catalog.CreateProductAsync(companyCen, request);
        return CreatedAtAction(nameof(GetProduct), new { companyCen, productCen = result.ProductCen }, result);
    }

    [HttpPut("products/{productCen}")]
    public async Task<IActionResult> UpdateProduct(string companyCen, string productCen, [FromBody] UpdateProductContractRequest request)
        => Ok(await _catalog.UpdateProductAsync(companyCen, productCen, request));

    [HttpPatch("products/{productCen}/status")]
    public async Task<IActionResult> UpdateProductStatus(string companyCen, string productCen, [FromBody] UpdateProductStatusContractRequest request)
        => Ok(await _catalog.UpdateProductStatusAsync(companyCen, productCen, request));

    // ════════════════════════════════════════
    // STOCK — InventoryStockContract
    // ════════════════════════════════════════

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
        await _inventory.ConsumeStockAsync(companyCen, request);
        return Ok(new { message = "Stock consumido exitosamente" });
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

    // ════════════════════════════════════════
    // KARDEX — InventoryDocumentsContract
    // ════════════════════════════════════════

    [HttpGet("products/{productCen}/kardex")]
    public async Task<IActionResult> GetKardex(
        string companyCen,
        string productCen,
        [FromQuery] string? warehouseCen = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
        => Ok(await _inventory.GetKardexAsync(companyCen, productCen, warehouseCen, from, to));

    // ════════════════════════════════════════
    // DOCUMENTS — InventoryDocumentsContract
    // ════════════════════════════════════════

    [HttpGet("documents")]
    public async Task<IActionResult> GetDocuments(
        string companyCen,
        [FromQuery] string? documentType = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
        => Ok(await _inventory.GetDocumentsAsync(companyCen, documentType, from, to));

    [HttpPost("documents")]
    public async Task<IActionResult> CreateDocument(string companyCen, [FromBody] CreateInventoryDocumentContractRequest request)
    {
        var result = await _inventory.CreateDocumentAsync(companyCen, request);
        return CreatedAtAction(nameof(GetDocuments), new { companyCen }, result);
    }
}