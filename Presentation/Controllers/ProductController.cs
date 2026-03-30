using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public ProductController(ICatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetProducts(int companyId) => 
        Ok(await _catalog.GetProductsAsync(companyId));

    [HttpPost("company/{companyId}")]
    public async Task<IActionResult> CreateProduct(int companyId, [FromBody] CreateProductRequest request) => 
        Ok(await _catalog.CreateProductAsync(companyId, request));

    [HttpPut("company/{companyId}/{productId}")]
    public async Task<IActionResult> UpdateProduct(int companyId, int productId, [FromBody] CreateProductRequest request)
    {
        await _catalog.UpdateProductAsync(companyId, productId, request);
        return NoContent();
    }

    [HttpDelete("company/{companyId}/{productId}")]
    public async Task<IActionResult> DeleteProduct(int companyId, int productId)
    {
        await _catalog.DeleteProductAsync(companyId, productId);
        return NoContent();
    }
}