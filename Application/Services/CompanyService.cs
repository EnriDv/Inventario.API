using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Domain.Exceptions;

namespace Inventario.API.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _uow;

    public CompanyService(IUnitOfWork uow) => _uow = uow;

    // ── Contract v1 ──────────────────────────────
    public async Task<List<CompanyContractDto>> GetAllAsync()
    {
        var companies = await _uow.Companies.GetAllAsync(c => c.Active);
        return companies.Select(ToContractDto).ToList();
    }

    public async Task<CompanyLookupContractDto?> GetByCenAsync(string companyCen)
    {
        // CEN for company = Id.ToString()
        if (!int.TryParse(companyCen, out var id)) return null;
        var company = await _uow.Companies.GetByIdAsync(id);
        if (company == null) return null;
        return new CompanyLookupContractDto
        {
            CompanyCen = company.Id.ToString(),
            Name = company.Name,
            Active = company.Active
        };
    }

    // ── Legacy ────────────────────────────────────
    public async Task<List<CompanyResponse>> GetActiveCompaniesAsync()
    {
        var companies = await _uow.Companies.GetAllAsync(c => c.Active);
        return companies.Select(c => new CompanyResponse { Id = c.Id, Name = c.Name }).ToList();
    }

    public async Task<bool> ValidateCompanyAsync(int companyId)
    {
        var company = await _uow.Companies.GetByIdAsync(companyId);
        return company != null && company.Active;
    }

    // ── Helpers ──────────────────────────────────
    private static CompanyContractDto ToContractDto(Company c) => new()
    {
        CompanyCen = c.Id.ToString(),
        Name = c.Name,
        Nit = c.Nit,
        Phone = c.Phone,
        Email = c.Email,
        Address = c.Address,
        City = c.City,
        Country = c.Country,
        Active = c.Active
    };
}