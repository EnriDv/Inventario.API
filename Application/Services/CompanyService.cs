using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Application.Common;

namespace Inventario.API.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _uow;

    public CompanyService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<CompanyContractDto>> GetAllAsync()
    {
        var companies = await _uow.Companies.GetAllAsync(c => !c.IsDeleted);
        return companies.Select(ToContractDto).ToList();
    }

    public async Task<CompanyLookupContractDto?> GetByCenAsync(string companyCen)
    {
        if (!CenParser.TryParse(companyCen, out var cen))
            return null;

        var company = (await _uow.Companies.GetAllAsync(c => c.Cen == cen && !c.IsDeleted)).FirstOrDefault();
        if (company == null) return null;

        return new CompanyLookupContractDto
        {
            CompanyId = company.Id,
            CompanyCen = CenParser.Format(company.Cen),
            Name = company.Name
        };
    }

    public async Task<List<CompanyResponse>> GetActiveCompaniesAsync()
    {
        var companies = await _uow.Companies.GetAllAsync(c => !c.IsDeleted);
        return companies.Select(c => new CompanyResponse { Id = c.Id, Name = c.Name }).ToList();
    }

    public async Task<bool> ValidateCompanyAsync(int companyId)
    {
        var company = await _uow.Companies.GetByIdAsync(companyId);
        return company != null && !company.IsDeleted;
    }

    private static CompanyContractDto ToContractDto(Company c) => new()
    {
        CompanyCen = CenParser.Format(c.Cen),
        Name = c.Name,
        IsActive = !c.IsDeleted
    };
}
