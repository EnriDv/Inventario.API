using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")] // Resultado: api/Location
public class LocationController : ControllerBase
{
    private readonly ILocationService _locationService;

    public LocationController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetLocations(int companyId) => 
        Ok(await _locationService.GetLocationsAsync(companyId));
}