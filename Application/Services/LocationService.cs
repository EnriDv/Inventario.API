using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Inventario.API.Application.Common;

namespace Inventario.API.Application.Services;

public class LocationService : ILocationService
{
    public Task<List<LocationResponse>> GetLocationsAsync(int companyId)
    {
        return Task.FromResult(new List<LocationResponse>());
    }

    public Task<List<LocationResponse>> GetLocationsByCompanyCenAsync(string companyCen)
    {
        return Task.FromResult(new List<LocationResponse>());
    }
}