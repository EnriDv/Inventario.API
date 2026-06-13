using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Domain.Exceptions;
using Inventario.API.Application.Common;

namespace Inventario.API.Application;

public static class InventarioCenResolver
{
    public static async Task<Company> ResolveCompanyAsync(IUnitOfWork uow, string companyCen)
    {
        var cen = CenParser.ParseRequired(companyCen, "empresa");
        var company = (await uow.Companies.GetAllAsync(c => c.Cen == cen)).FirstOrDefault();
        if (company == null || company.IsDeleted)
            throw new InventoryNotFoundException($"Empresa no encontrada: {companyCen}");
        return company;
    }

    public static async Task<int> ResolveCompanyIdAsync(IUnitOfWork uow, string companyCen) =>
        (await ResolveCompanyAsync(uow, companyCen)).Id;

    public static async Task<int> ResolveProductIdAsync(IUnitOfWork uow, int companyId, string productCen)
    {
        var cen = CenParser.ParseRequired(productCen, "producto");
        var product = (await uow.Products.GetAllAsync(p => p.CompanyId == companyId && p.Cen == cen))
            .FirstOrDefault();
        return product?.Id ?? throw new InventoryNotFoundException($"Producto no encontrado: {productCen}");
    }

    public static async Task<int> ResolveWarehouseIdAsync(IUnitOfWork uow, int companyId, string warehouseCen)
    {
        var cen = CenParser.ParseRequired(warehouseCen, "bodega");
        var warehouse = (await uow.Warehouses.GetAllAsync(w => w.CompanyId == companyId && w.Cen == cen))
            .FirstOrDefault();
        return warehouse?.Id ?? throw new InventoryNotFoundException($"Almacén no encontrado: {warehouseCen}");
    }

    public static async Task<int> ResolveMainWarehouseIdAsync(IUnitOfWork uow, int companyId)
    {
        var config = (await uow.WarehouseConfigurations.GetAllAsync(w => w.CompanyId == companyId && !w.IsDeleted)).FirstOrDefault();
        return config?.MainWarehouseId ?? throw new InventoryException("No se encontró la bodega principal configurada para esta empresa.");
    }

    public static async Task<string> ResolveMainWarehouseCenAsync(IUnitOfWork uow, int companyId)
    {
        var config = (await uow.WarehouseConfigurations.GetAllAsync(w => w.CompanyId == companyId && !w.IsDeleted)).FirstOrDefault();
        return config == null
            ? throw new InventoryException("No se encontró la bodega principal configurada para esta empresa.")
            : CenParser.Format(config.MainWarehouseCen);
    }

    public static async Task<int> ResolveCategoryIdAsync(IUnitOfWork uow, int companyId, string categoryCen)
    {
        var cen = CenParser.ParseRequired(categoryCen, "categoría");
        var category = (await uow.Categories.GetAllAsync(c => c.CompanyId == companyId && c.Cen == cen))
            .FirstOrDefault();
        return category?.Id ?? throw new InventoryNotFoundException($"Categoría no encontrada: {categoryCen}");
    }

    public static async Task<int> ResolveUnitIdAsync(IUnitOfWork uow, string unitCen)
    {
        var cen = CenParser.ParseRequired(unitCen, "unidad");
        var unit = (await uow.Units.GetAllAsync(u => u.Cen == cen)).FirstOrDefault();
        return unit?.Id ?? throw new InventoryNotFoundException($"Unidad no encontrada: {unitCen}");
    }

    public static Task<int> ResolveLocationIdAsync(IUnitOfWork uow, int companyId, string locationCen)
        => ResolveWarehouseIdAsync(uow, companyId, locationCen);
}
