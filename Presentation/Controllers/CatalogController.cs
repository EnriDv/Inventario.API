using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public CatalogController(ICatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet("company/{companyId}/products")]
    public async Task<IActionResult> GetProducts(int companyId) => 
        Ok(await _catalog.GetProductsAsync(companyId));

    [HttpPost("company/{companyId}/products")]
    public async Task<IActionResult> CreateProduct(int companyId, [FromBody] CreateProductRequest request) => 
        Ok(await _catalog.CreateProductAsync(companyId, request));

    [HttpPut("company/{companyId}/products/{productId}")]
    public async Task<IActionResult> UpdateProduct(int companyId, int productId, [FromBody] CreateProductRequest request)
    {
        await _catalog.UpdateProductAsync(companyId, productId, request);
        return NoContent();
    }

    [HttpDelete("company/{companyId}/products/{productId}")]
    public async Task<IActionResult> DeleteProduct(int companyId, int productId)
    {
        await _catalog.DeleteProductAsync(companyId, productId);
        return NoContent();
    }

    [HttpGet("company/{companyId}/categories")]
    public async Task<IActionResult> GetCategories(int companyId) => 
        Ok(await _catalog.GetCategoriesAsync(companyId));

    [HttpPost("company/{companyId}/categories")]
    public async Task<IActionResult> CreateCategory(int companyId, [FromBody] CreateCategoryRequest request) => 
        Ok(await _catalog.CreateCategoryAsync(companyId, request));

    [HttpGet("company/{companyId}/warehouses")]
    public async Task<IActionResult> GetWarehouses(int companyId) => 
        Ok(await _catalog.GetWarehousesAsync(companyId));

    [HttpPost("company/{companyId}/warehouses")]
    public async Task<IActionResult> CreateWarehouse(int companyId, [FromBody] CreateWarehouseRequest request) => 
        Ok(await _catalog.CreateWarehouseAsync(companyId, request));
}