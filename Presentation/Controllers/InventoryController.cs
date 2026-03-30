using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

[ApiController]
[Route("api/company/{companyId}/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventory;

    public InventoryController(IInventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(int companyId) => Ok(await _inventory.GetDashboardAsync(companyId));

    [HttpGet("stock/warehouse/{warehouseId}")]
    public async Task<IActionResult> GetStockByWarehouse(int companyId, int warehouseId) => Ok(await _inventory.GetStockByWarehouseAsync(companyId, warehouseId));

    [HttpGet("stock/product/{productId}")]
    public async Task<IActionResult> GetStockByProduct(int companyId, int productId) => Ok(await _inventory.GetStockByProductAsync(companyId, productId));

    [HttpPost("adjustments")]
    public async Task<IActionResult> AdjustStock(int companyId, [FromBody] AdjustStockRequest request)
    {
        await _inventory.AdjustStockAsync(companyId, request);
        return Ok(new { message = "Stock ajustado exitosamente" });
    }

    [HttpPost("documents")]
    public async Task<IActionResult> CreateDocument(int companyId, [FromBody] CreateOperationDocumentRequest request) => Ok(await _inventory.CreateDocumentDraftAsync(companyId, request));

    [HttpGet("documents")]
    public async Task<IActionResult> GetDocuments(int companyId) => Ok(await _inventory.GetDocumentsAsync(companyId));

    [HttpPost("documents/{documentId}/confirm")]
    public async Task<IActionResult> ConfirmDocument(int companyId, int documentId)
    {
        await _inventory.ConfirmDocumentAsync(companyId, documentId);
        return Ok(new { message = "Documento confirmado exitosamente" });
    }
}