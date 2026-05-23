// LocationController — endpoint interno, NO parte del contrato v1.
// Se mantiene únicamente para administración interna.

using Microsoft.AspNetCore.Mvc;
using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;

namespace Inventario.API.Presentation.Controllers;

// ya no existe en la logica / depreado
[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(IgnoreApi = true)]
public class LocationController : ControllerBase
{
    private readonly ILocationService _locationService;
    public LocationController(ILocationService locationService) => _locationService = locationService;

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetLocations(int companyId)
        => Ok(await _locationService.GetLocationsAsync(companyId));
}