using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Domain.Exceptions;

namespace Inventario.API.Application.Services;

public class CatalogService : ICatalogService
{
    private readonly IUnitOfWork _uow;

    public CatalogService(IUnitOfWork uow) => _uow = uow;

    // ── Helpers ──────────────────────────────────
    private async Task<int> ResolveCompanyIdAsync(string companyCen)
    {
        if (!int.TryParse(companyCen, out var id))
            throw new InventoryException($"CEN de empresa inválido: {companyCen}");
        var company = await _uow.Companies.GetByIdAsync(id);
        if (company == null || !company.Active)
            throw new InventoryException($"Empresa no encontrada: {companyCen}");
        return id;
    }

    // ── PRODUCTS ─────────────────────────────────
    public async Task<List<ProductContractDto>> GetProductsAsync(string companyCen, string? search = null, string? categoryCen = null, string? status = null)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId
                 && (search == null || p.Name.Contains(search) || p.Sku.Contains(search))
                 && (categoryCen == null || p.Category!.Code == categoryCen),
            "Category,UnitMeasure");

        if (status != null)
            products = products.Where(p => GetStatus(p) == status);

        return products.Select(ToContractDto).ToList();
    }

    public async Task<ProductContractDto?> GetProductByCenAsync(string companyCen, string productCen)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && p.Code == productCen,
            "Category,UnitMeasure");
        var p = products.FirstOrDefault();
        return p == null ? null : ToContractDto(p);
    }

    public async Task<List<ProductLookupContractDto>> GetProductLookupAsync(string companyCen, string? search = null)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && p.Active
                 && (search == null || p.Name.Contains(search) || p.Sku.Contains(search)));
        return products.Select(p => new ProductLookupContractDto
        {
            ProductCen = p.Code,
            Name = p.Name,
            Sku = p.Sku,
            Price = p.Price
        }).ToList();
    }

    public async Task<List<SellableProductContractDto>> GetSellableProductsAsync(
        string companyCen, string? search = null, string? categoryCen = null, string? warehouseCen = null, bool onlyAvailable = true)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && p.Active
                 && (search == null || p.Name.Contains(search) || p.Sku.Contains(search))
                 && (categoryCen == null || p.Category!.Code == categoryCen),
            "Category,UnitMeasure,Stocks");

        // Check stock if filtering by availability
        var sellable = products.Where(p => !onlyAvailable || !p.IsOutOfStock);

        return sellable.Select(p =>
        {
            var totalStock = p.Stocks?.Sum(s => s.Quantity) ?? 0;
            return new SellableProductContractDto
            {
                ProductCen = p.Code,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CategoryCen = p.Category?.Code,
                CategoryName = p.Category?.Name,
                UnitCen = p.UnitMeasure?.Code,
                StationCode = p.StationCode,
                HasStock = totalStock > 0,
                CurrentStock = totalStock
            };
        }).ToList();
    }

    public async Task<ProductContractDto> CreateProductAsync(string companyCen, CreateProductContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);

        // Resolve category & unit by CEN
        Category? category = null;
        if (request.CategoryCen != null)
        {
            var cats = await _uow.Categories.GetAllAsync(c => c.CompanyId == companyId && c.Code == request.CategoryCen);
            category = cats.FirstOrDefault();
        }

        UnitsMeasure? unit = null;
        if (request.UnitCen != null)
        {
            var units = await _uow.UnitsMeasure.GetAllAsync(u => u.Code == request.UnitCen);
            unit = units.FirstOrDefault();
        }

        var code = request.Sku ?? $"PRD-{DateTime.UtcNow.Ticks}";
        var product = new Product
        {
            CompanyId = companyId,
            Name = request.Name,
            Sku = request.Sku ?? code,
            Code = code,
            Description = request.Description,
            CategoryId = category?.Id,
            UnitMeasureId = unit?.Id,
            Price = request.Price,
            Cost = request.Cost,
            TrackStock = request.TrackStock,
            StationCode = request.StationCode,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Active = true,
            IsOutOfStock = false
        };

        await _uow.Products.AddAsync(product);
        await _uow.SaveAsync();

        product.Category = category;
        product.UnitMeasure = unit;
        return ToContractDto(product);
    }

    public async Task<ProductContractDto> UpdateProductAsync(string companyCen, string productCen, UpdateProductContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && p.Code == productCen, "Category,UnitMeasure");
        var product = products.FirstOrDefault()
            ?? throw new InventoryException($"Producto no encontrado: {productCen}");

        if (request.Name != null) product.Name = request.Name;
        if (request.Description != null) product.Description = request.Description;
        if (request.Price.HasValue) product.Price = request.Price.Value;
        if (request.Cost.HasValue) product.Cost = request.Cost.Value;
        if (request.StationCode != null) product.StationCode = request.StationCode;

        if (request.CategoryCen != null)
        {
            var cats = await _uow.Categories.GetAllAsync(c => c.CompanyId == companyId && c.Code == request.CategoryCen);
            product.CategoryId = cats.FirstOrDefault()?.Id;
        }
        if (request.UnitCen != null)
        {
            var units = await _uow.UnitsMeasure.GetAllAsync(u => u.Code == request.UnitCen);
            product.UnitMeasureId = units.FirstOrDefault()?.Id;
        }

        product.UpdatedAt = DateTime.UtcNow;
        _uow.Products.Update(product);
        await _uow.SaveAsync();

        // Reload navigations
        var updated = await _uow.Products.GetAllAsync(p => p.Id == product.Id, "Category,UnitMeasure");
        return ToContractDto(updated.First());
    }

    public async Task<ProductContractDto> UpdateProductStatusAsync(string companyCen, string productCen, UpdateProductStatusContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && p.Code == productCen, "Category,UnitMeasure");
        var product = products.FirstOrDefault()
            ?? throw new InventoryException($"Producto no encontrado: {productCen}");

        product.Active = request.Status == "active";
        product.IsOutOfStock = request.Status == "out_of_stock";
        product.UpdatedAt = DateTime.UtcNow;

        _uow.Products.Update(product);
        await _uow.SaveAsync();

        return ToContractDto(product);
    }

    // ── CATEGORIES ────────────────────────────────
    public async Task<List<CategoryContractDto>> GetCategoriesAsync(string companyCen)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var cats = await _uow.Categories.GetAllAsync(c => c.CompanyId == companyId && c.Active);
        return cats.Select(c => new CategoryContractDto
        {
            CategoryCen = c.Code,
            Name = c.Name,
            Description = c.Description,
            Active = c.Active
        }).ToList();
    }

    public async Task<CategoryContractDto> CreateCategoryAsync(string companyCen, CreateCategoryContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var code = request.Code ?? $"CAT-{DateTime.UtcNow.Ticks}";
        var category = new Category
        {
            CompanyId = companyId,
            Name = request.Name,
            Code = code,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Active = true
        };
        await _uow.Categories.AddAsync(category);
        await _uow.SaveAsync();

        return new CategoryContractDto { CategoryCen = category.Code, Name = category.Name, Description = category.Description, Active = true };
    }

    public async Task<CategoryContractDto> UpdateCategoryAsync(string companyCen, string categoryCen, CreateCategoryContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var cats = await _uow.Categories.GetAllAsync(c => c.CompanyId == companyId && c.Code == categoryCen);
        var category = cats.FirstOrDefault()
            ?? throw new InventoryException($"Categoría no encontrada: {categoryCen}");

        category.Name = request.Name;
        if (request.Description != null) category.Description = request.Description;
        category.UpdatedAt = DateTime.UtcNow;

        _uow.Categories.Update(category);
        await _uow.SaveAsync();

        return new CategoryContractDto { CategoryCen = category.Code, Name = category.Name, Description = category.Description, Active = category.Active };
    }

    // ── UNITS ─────────────────────────────────────
    public async Task<List<UnitContractDto>> GetUnitsAsync(string companyCen)
    {
        // Units are global (not per company) in the current schema
        await ResolveCompanyIdAsync(companyCen); // just validate company exists
        var units = await _uow.UnitsMeasure.GetAllAsync(u => u.Active);
        return units.Select(u => new UnitContractDto
        {
            UnitCen = u.Code,
            Name = u.Name,
            Abbreviation = u.Abbreviation,
            Active = u.Active
        }).ToList();
    }

    public async Task<UnitContractDto> CreateUnitAsync(string companyCen, CreateUnitContractRequest request)
    {
        await ResolveCompanyIdAsync(companyCen);
        var unit = new UnitsMeasure
        {
            Code = request.Code,
            Name = request.Name,
            Abbreviation = request.Abbreviation,
            Active = true,
            CreatedAt = DateTime.UtcNow
        };
        await _uow.UnitsMeasure.AddAsync(unit);
        await _uow.SaveAsync();

        return new UnitContractDto { UnitCen = unit.Code, Name = unit.Name, Abbreviation = unit.Abbreviation, Active = true };
    }

    public async Task<UnitContractDto> UpdateUnitAsync(string companyCen, string unitCen, CreateUnitContractRequest request)
    {
        await ResolveCompanyIdAsync(companyCen);
        var units = await _uow.UnitsMeasure.GetAllAsync(u => u.Code == unitCen);
        var unit = units.FirstOrDefault()
            ?? throw new InventoryException($"Unidad no encontrada: {unitCen}");

        unit.Name = request.Name;
        if (request.Abbreviation != null) unit.Abbreviation = request.Abbreviation;

        _uow.UnitsMeasure.Update(unit);
        await _uow.SaveAsync();

        return new UnitContractDto { UnitCen = unit.Code, Name = unit.Name, Abbreviation = unit.Abbreviation, Active = unit.Active };
    }

    // ── WAREHOUSES ────────────────────────────────
    public async Task<List<WarehouseContractDto>> GetWarehousesAsync(string companyCen)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var warehouses = await _uow.Warehouses.GetAllAsync(w => w.CompanyId == companyId && w.Active, "Location");
        return warehouses.Select(w => new WarehouseContractDto
        {
            WarehouseCen = w.Code,
            Name = w.Name,
            Description = w.Description,
            LocationName = w.Location?.Name,
            Active = w.Active
        }).ToList();
    }

    public async Task<WarehouseContractDto> CreateWarehouseAsync(string companyCen, CreateWarehouseContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);

        // Resolve location
        int locationId = 1; // default fallback
        if (request.LocationCen != null)
        {
            var locs = await _uow.Locations.GetAllAsync(l => l.CompanyId == companyId && l.Code == request.LocationCen);
            locationId = locs.FirstOrDefault()?.Id ?? 1;
        }
        else
        {
            var locs = await _uow.Locations.GetAllAsync(l => l.CompanyId == companyId && l.Active);
            locationId = locs.FirstOrDefault()?.Id ?? 1;
        }

        var code = request.Code ?? $"WH-{DateTime.UtcNow.Ticks}";
        var warehouse = new Warehouse
        {
            CompanyId = companyId,
            LocationId = locationId,
            Name = request.Name,
            Code = code,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Active = true
        };

        await _uow.Warehouses.AddAsync(warehouse);
        await _uow.SaveAsync();

        return new WarehouseContractDto { WarehouseCen = warehouse.Code, Name = warehouse.Name, Active = true };
    }

    // ── Private mapper ────────────────────────────
    private static string GetStatus(Product p)
    {
        if (!p.Active) return "inactive";
        if (p.IsOutOfStock) return "out_of_stock";
        return "active";
    }

    private static ProductContractDto ToContractDto(Product p) => new()
    {
        ProductCen = p.Code,
        Sku = p.Sku,
        Name = p.Name,
        Description = p.Description,
        CategoryCen = p.Category?.Code,
        CategoryName = p.Category?.Name,
        UnitCen = p.UnitMeasure?.Code,
        UnitName = p.UnitMeasure?.Name,
        Price = p.Price,
        Cost = p.Cost,
        TrackStock = p.TrackStock,
        Status = GetStatus(p),
        StationCode = p.StationCode,
        CreatedAt = p.CreatedAt
    };
}