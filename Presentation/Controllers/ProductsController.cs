using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

[ApiController]
[Route("api/inventory/companies/{companyCen}/products")]
public class ProductsController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public ProductsController(ICatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts(
        string companyCen,
        [FromQuery] string? search = null,
        [FromQuery] string? categoryCen = null,
        [FromQuery] string? status = null)
        => Ok(await _catalog.GetProductsAsync(companyCen, search, categoryCen, status));

    [HttpPost]
    public async Task<IActionResult> CreateProduct(string companyCen, [FromBody] CreateProductContractRequest request)
    {
        var result = await _catalog.CreateProductAsync(companyCen, request);
        return CreatedAtAction(nameof(GetProducts), new { companyCen }, result);
    }

    [HttpPost("lookup")]
    public async Task<IActionResult> GetProductLookup(string companyCen, [FromBody] ProductLookupContractRequest request)
        => Ok(await _catalog.GetProductLookupAsync(companyCen, request.ProductCens));

    [HttpPut("{productCen}")]
    public async Task<IActionResult> UpdateProduct(string companyCen, string productCen, [FromBody] UpdateProductContractRequest request)
        => Ok(await _catalog.UpdateProductAsync(companyCen, productCen, request));

    [HttpPatch("{productCen}/status")]
    public async Task<IActionResult> UpdateProductStatus(string companyCen, string productCen, [FromBody] UpdateProductStatusContractRequest request)
        => Ok(await _catalog.UpdateProductStatusAsync(companyCen, productCen, request));
}
