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