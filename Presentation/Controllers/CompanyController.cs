using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

/// <summary>
/// InventoryCompaniesContract — Parte del contrato público v1
/// GET /api/inventory/companies
/// GET /api/inventory/companies/{companyCen}
/// </summary>
[ApiController]
[Route("api/inventory")]

public class CompanyController : ControllerBase
{
    private readonly ICompanyService _service;

    public CompanyController(ICompanyService service)
    {
        _service = service;
    }

    [HttpGet("companies")]
    public async Task<IActionResult> GetCompanies()
        => Ok(await _service.GetAllAsync());

    [HttpGet("companies/{companyCen}")]
    public async Task<IActionResult> GetCompany(string companyCen)
    {
        var company = await _service.GetByCenAsync(companyCen);
        return company == null ? NotFound() : Ok(company);
    }
}