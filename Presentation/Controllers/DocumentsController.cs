using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

/// <summary>
/// InventoryDocumentsContract - Documentos de inventario y Kardex
/// Base: /api/inventory/companies/{companyCen}
/// </summary>
[ApiController]
[Route("api/inventory/companies/{companyCen}")]
public class DocumentsController : ControllerBase
{
    private readonly IInventoryService _inventory;

    public DocumentsController(IInventoryService inventory)
    {
        _inventory = inventory;
    }

    /// <summary>
    /// GET /api/inventory/companies/{companyCen}/documents
    /// Lista documentos de inventario filtrando por tipo y rango de fechas
    /// </summary>
    [HttpGet("documents")]
    public async Task<IActionResult> GetDocuments(
        string companyCen,
        [FromQuery] string? documentType = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
        => Ok(await _inventory.GetDocumentsAsync(companyCen, documentType, from, to));

    /// <summary>
    /// POST /api/inventory/companies/{companyCen}/documents
    /// Crea un documento de inventario para registrar un movimiento formal
    /// </summary>
    [HttpPost("documents")]
    public async Task<IActionResult> CreateDocument(string companyCen, [FromBody] CreateInventoryDocumentContractRequest request)
    {
        var result = await _inventory.CreateDocumentAsync(companyCen, request);
        return CreatedAtAction(nameof(GetDocuments), new { companyCen }, result);
    }

    /// <summary>
    /// GET /api/inventory/companies/{companyCen}/products/{productCen}/kardex
    /// Obtiene el kardex (historial) de un producto en una bodega y rango de fechas
    /// </summary>
    [HttpGet("products/{productCen}/kardex")]
    public async Task<IActionResult> GetKardex(
        string companyCen,
        string productCen,
        [FromQuery] string? warehouseCen = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
        => Ok(await _inventory.GetKardexAsync(companyCen, productCen, warehouseCen, from, to));
}
