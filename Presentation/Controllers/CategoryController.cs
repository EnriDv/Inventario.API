using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")] // Resultado: api/Category
public class CategoryController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public CategoryController(ICatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetCategories(int companyId) => 
        Ok(await _catalog.GetCategoriesAsync(companyId));

    [HttpPost("company/{companyId}")]
    public async Task<IActionResult> CreateCategory(int companyId, [FromBody] CreateCategoryRequest request) => 
        Ok(await _catalog.CreateCategoryAsync(companyId, request));
}