using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

[ApiController]
[Route("api/v1/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventory;

    public InventoryController(IInventoryService inventory)
    {
        _inventory = inventory;
    }

    private int GetCompanyIdFromHeader()
    {
        var header = Request.Headers["X-Company-Id"].ToString();
        return int.TryParse(header, out var companyId) ? companyId : throw new InvalidOperationException("X-Company-Id header is required");
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard() => Ok(await _inventory.GetDashboardAsync(GetCompanyIdFromHeader()));

    [HttpGet("products")]
    public async Task<IActionResult> GetProducts() => Ok(await _inventory.GetProductsAsync(GetCompanyIdFromHeader()));

    [HttpGet("products/{productId}/stock")]
    public async Task<IActionResult> GetStockByProduct(int productId) => Ok(await _inventory.GetStockByProductAsync(GetCompanyIdFromHeader(), productId));

    [HttpGet("warehouses/{warehouseId}/stock")]
    public async Task<IActionResult> GetStockByWarehouse(int warehouseId) => Ok(await _inventory.GetStockByWarehouseAsync(GetCompanyIdFromHeader(), warehouseId));

    [HttpGet("products/{productId}/movements")]
    public async Task<IActionResult> GetProductMovements(int productId) => Ok(await _inventory.GetProductMovementsAsync(GetCompanyIdFromHeader(), productId));

    [HttpPost("products/{productId}/stock-adjustments")]
    public async Task<IActionResult> AdjustStock(int productId, [FromBody] AdjustStockRequest request)
    {
        request.ProductId = productId;
        await _inventory.AdjustStockAsync(GetCompanyIdFromHeader(), request);
        return CreatedAtAction(nameof(GetStockByProduct), new { productId });
    }

    [HttpGet("documents")]
    public async Task<IActionResult> GetDocuments() => Ok(await _inventory.GetDocumentsAsync(GetCompanyIdFromHeader()));

    [HttpGet("documents/{documentId}")]
    public async Task<IActionResult> GetDocument(int documentId) => Ok(await _inventory.GetDocumentAsync(GetCompanyIdFromHeader(), documentId));

    [HttpPost("documents/{documentId}/confirm")]
    public async Task<IActionResult> ConfirmDocument(int documentId)
    {
        await _inventory.ConfirmDocumentAsync(GetCompanyIdFromHeader(), documentId);
        return Ok(new { message = "Documento confirmado exitosamente" });
    }
}