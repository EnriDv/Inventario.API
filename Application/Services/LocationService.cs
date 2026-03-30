using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;

namespace Inventario.API.Application.Services;

public class LocationService : ILocationService
{
    private readonly IUnitOfWork _uow;

    public LocationService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<List<LocationResponse>> GetLocationsAsync(int companyId)
    {
        var locations = await _uow.Locations.GetAllAsync(l => l.CompanyId == companyId && l.Active);
        return locations.Select(l => new LocationResponse
        {
            Id = l.Id,
            Name = l.Name,
            Address = l.Address ?? string.Empty,
            Active = l.Active
        }).ToList();
    }
}