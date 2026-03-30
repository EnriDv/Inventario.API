using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;

namespace Inventario.API.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _uow;

    public CompanyService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<List<CompanyResponse>> GetActiveCompaniesAsync()
    {
        var companies = await _uow.Companies.GetAllAsync(c => c.Active);
        return companies.Select(c => new CompanyResponse 
        { 
            Id = c.Id, 
            Name = c.Name 
        }).ToList();
    }

    public async Task<bool> ValidateCompanyAsync(int companyId)
    {
        var company = await _uow.Companies.GetByIdAsync(companyId);
        return company != null && company.Active;
    }
}