using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Domain.Exceptions;
using Inventario.API.Application.Common;

namespace Inventario.API.Application.Services;

public class CatalogService : ICatalogService
{
    private readonly IUnitOfWork _uow;

    public CatalogService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<ProductContractDto>> GetProductsAsync(string companyCen, string? search = null, string? categoryCen = null, string? status = null)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var categoryCenGuid = categoryCen != null ? CenParser.ParseRequired(categoryCen, "categoría") : (Guid?)null;

        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && !p.IsDeleted
                 && (categoryCenGuid == null || p.Category!.Cen == categoryCenGuid),
            "Category,Unit,CoreProduct,ProductsWarehouses");

        var filtered = products.AsEnumerable();
        if (search != null)
            filtered = filtered.Where(p =>
                (p.CoreProduct?.Name ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase)
                || p.Sku.Contains(search, StringComparison.OrdinalIgnoreCase) || p.Cen.ToString().Contains(search, StringComparison.OrdinalIgnoreCase));
        if (status != null)
            filtered = filtered.Where(p => GetStatus(p) == status.ToUpperInvariant());

        return  filtered.Select(ToContractDto).ToList();
    }

    public async Task<ProductContractDto?> GetProductByCenAsync(string companyCen, string productCen)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && !p.IsDeleted && p.Cen == CenParser.ParseRequired(productCen, "producto"),
            "Category,Unit,CoreProduct,ProductsWarehouses");
        var p = products.FirstOrDefault();
        return p == null ? null : ToContractDto(p);
    }

    public async Task<List<ProductLookupContractDto>> GetProductLookupAsync(string companyCen, List<string> productCens)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var parsedCens = productCens.Select(cen => CenParser.ParseRequired(cen, "producto")).ToList();

        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && p.IsActive && !p.IsDeleted && parsedCens.Contains(p.Cen),
            "CoreProduct,Category");

        return products.Select(p => new ProductLookupContractDto
        {
            ProductCen = CenParser.Format(p.Cen),
            Name = p.CoreProduct?.Name ?? p.Sku,
            Sku = p.Sku,
            SalePrice = p.SellPrice,
            CategoryCen = p.Category != null ? CenParser.Format(p.Category.Cen) : null,
            CategoryName = p.Category?.Name
        }).ToList();
    }

    public async Task<List<SellableProductContractDto>> GetSellableProductsAsync(
        string companyCen, string? search = null, string? categoryCen = null, string? warehouseCen = null, bool onlyAvailable = true)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var categoryCenGuid = categoryCen != null ? CenParser.ParseRequired(categoryCen, "categoría") : (Guid?)null;

        string effectiveWarehouseCen;
        if (string.IsNullOrWhiteSpace(warehouseCen))
        {
            effectiveWarehouseCen = await InventarioCenResolver.ResolveMainWarehouseCenAsync(_uow, companyId);
        }
        else
        {
            effectiveWarehouseCen = warehouseCen;
        }
        var warehouseCenGuid = CenParser.ParseRequired(effectiveWarehouseCen, "bodega");

        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && p.IsActive && !p.IsDeleted
                 && (categoryCenGuid == null || p.Category!.Cen == categoryCenGuid),
            "Category,Unit,CoreProduct,ProductsWarehouses.Warehouse");

        var filtered = products.AsEnumerable();
        if (search != null)
            filtered = filtered.Where(p =>
                (p.CoreProduct?.Name ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase)
                || p.Sku.Contains(search, StringComparison.OrdinalIgnoreCase));

        return filtered
            .Select(p =>
            {
                var totalStock = p.ProductsWarehouses
                    .Where(pw => pw.Warehouse.Cen == warehouseCenGuid && !pw.IsDeleted)
                    .Sum(pw => pw.Quantity);
                return new SellableProductContractDto
                {
                    ProductCen = CenParser.Format(p.Cen),
                    Name = p.CoreProduct?.Name ?? p.Sku,
                    Description = p.Description,
                    SalePrice = p.SellPrice,
                    CategoryCen = p.Category != null ? CenParser.Format(p.Category.Cen) : null,
                    CategoryName = p.Category?.Name,
                    UnitCen = p.Unit != null ? CenParser.Format(p.Unit.Cen) : null,
                    StationCode = p.StationCode,
                    AvailableQuantity = totalStock,
                    IsAvailable = totalStock > 0
                };
            })
            .Where(dto => !onlyAvailable || dto.AvailableQuantity > 0)
            .ToList();
    }

    public async Task<ProductContractDto> CreateProductAsync(string companyCen, CreateProductContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);

        Category? category = null;
        if (request.CategoryCen != null)
        {
            var cats = await _uow.Categories.GetAllAsync(c =>
                c.CompanyId == companyId && c.Cen == CenParser.ParseRequired(request.CategoryCen, "categoría"));
            category = cats.FirstOrDefault();
        }

        Unit? unit = null;
        if (request.UnitCen != null)
        {
            var units = await _uow.Units.GetAllAsync(u => u.Cen == CenParser.ParseRequired(request.UnitCen, "unidad"));
            unit = units.FirstOrDefault();
        }

        var coreProduct = new CoreProduct
        {
            Name = request.Name,
            IsGlobalProduct = false
        };
        await _uow.CoreProducts.AddAsync(coreProduct);
        await _uow.SaveAsync();

        var product = new Product
        {
            Cen = Guid.NewGuid(),
            CompanyId = companyId,
            Sku = request.Sku ?? $"PRD-{DateTime.UtcNow.Ticks}",
            Description = request.Description,
            CategoryId = category?.Id ?? await GetDefaultCategoryIdAsync(companyId),
            UnitId = unit?.Id ?? await GetDefaultUnitIdAsync(companyId),
            CoreProductId = coreProduct.Id,
            SellPrice = request.SalePrice,
            CurrentCost = request.CostPrice,
            StationCode = request.StationCode,
            IsActive = true,
            IsDeleted = false,
            ProductStatusId = 1,
            ReorderLevel = (int)request.ReorderLevel
        };

        await _uow.Products.AddAsync(product);
        await _uow.SaveAsync();

        product.CoreProduct = coreProduct;
        product.Category = category!;
        product.Unit = unit!;
        return ToContractDto(product);
    }

    public async Task<ProductContractDto> UpdateProductAsync(string companyCen, string productCen, UpdateProductContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var productCenGuid = CenParser.ParseRequired(productCen, "producto");
        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && !p.IsDeleted && p.Cen == productCenGuid,
            "Category,Unit,CoreProduct");
        var product = products.FirstOrDefault()
            ?? throw new InventoryNotFoundException($"Producto no encontrado: {productCen}");

        if (request.Name != null) product.CoreProduct.Name = request.Name;
        if (request.Description != null) product.Description = request.Description;
        if (request.SalePrice.HasValue) product.SellPrice = request.SalePrice.Value;
        if (request.CostPrice.HasValue) product.CurrentCost = request.CostPrice.Value;
        if (request.ReorderLevel.HasValue) product.ReorderLevel = (int)request.ReorderLevel.Value;
        if (request.StationCode != null) product.StationCode = request.StationCode;
        if (request.Sku != null) product.Sku = request.Sku;

        if (request.CategoryCen != null)
        {
            var cats = await _uow.Categories.GetAllAsync(c =>
                c.CompanyId == companyId && c.Cen == CenParser.ParseRequired(request.CategoryCen, "categoría"));
            var cat = cats.FirstOrDefault();
            if (cat != null) product.CategoryId = cat.Id;
        }
        if (request.UnitCen != null)
        {
            var units = await _uow.Units.GetAllAsync(u => u.Cen == CenParser.ParseRequired(request.UnitCen, "unidad"));
            var unit = units.FirstOrDefault();
            if (unit != null) product.UnitId = unit.Id;
        }

        _uow.Products.Update(product);
        await _uow.SaveAsync();

        var updated = await _uow.Products.GetAllAsync(p => p.Id == product.Id, "Category,Unit,CoreProduct");
        return ToContractDto(updated.First());
    }

    public async Task<ProductContractDto> UpdateProductStatusAsync(string companyCen, string productCen, UpdateProductStatusContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var productCenGuid = CenParser.ParseRequired(productCen, "producto");
        var products = await _uow.Products.GetAllAsync(
            p => p.CompanyId == companyId && !p.IsDeleted && p.Cen == productCenGuid,
            "Category,Unit,CoreProduct");
        var product = products.FirstOrDefault()
            ?? throw new InventoryNotFoundException($"Producto no encontrado: {productCen}");

        product.IsActive = request.Status.ToUpperInvariant() == "ACTIVE";

        _uow.Products.Update(product);
        await _uow.SaveAsync();

        return ToContractDto(product);
    }

    // ── CATEGORIES ────────────────────────────────
    public async Task<List<CategoryContractDto>> GetCategoriesAsync(string companyCen)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var cats = await _uow.Categories.GetAllAsync(c => c.CompanyId == companyId && !c.IsDeleted);
        return cats.Select(c => new CategoryContractDto
        {
            CategoryCen = CenParser.Format(c.Cen),
            Name = c.Name,
            Description = c.Description,
            IsActive = !c.IsDeleted
        }).ToList();
    }

    public async Task<CategoryContractDto> CreateCategoryAsync(string companyCen, CreateCategoryContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var category = new Category
        {
            Cen = Guid.NewGuid(),
            CompanyId = companyId,
            Name = request.Name,
            Description = request.Description,
            IsDeleted = false
        };
        await _uow.Categories.AddAsync(category);
        await _uow.SaveAsync();

        return new CategoryContractDto
        {
            CategoryCen = CenParser.Format(category.Cen),
            Name = category.Name,
            Description = category.Description,
            IsActive = true
        };
    }

    public async Task<CategoryContractDto> UpdateCategoryAsync(string companyCen, string categoryCen, CreateCategoryContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var cats = await _uow.Categories.GetAllAsync(c =>
            c.CompanyId == companyId && c.Cen == CenParser.ParseRequired(categoryCen, "categoría"));
        var category = cats.FirstOrDefault()
            ?? throw new InventoryNotFoundException($"Categoría no encontrada: {categoryCen}");

        category.Name = request.Name;
        if (request.Description != null) category.Description = request.Description;

        _uow.Categories.Update(category);
        await _uow.SaveAsync();

        return new CategoryContractDto
        {
            CategoryCen = CenParser.Format(category.Cen),
            Name = category.Name,
            Description = category.Description,
            IsActive = !category.IsDeleted
        };
    }

    public async Task<List<UnitContractDto>> GetUnitsAsync(string companyCen)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var units = await _uow.Units.GetAllAsync(u => u.CompanyId == companyId && !u.IsDeleted);
        return units.Select(u => new UnitContractDto
        {
            UnitCen = CenParser.Format(u.Cen),
            Name = u.Name,
            Abbreviation = u.Abbreviation,
            IsActive = !u.IsDeleted
        }).ToList();
    }

    public async Task<UnitContractDto> CreateUnitAsync(string companyCen, CreateUnitContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var unit = new Unit
        {
            Cen = Guid.NewGuid(),
            Name = request.Name,
            Abbreviation = request.Abbreviation ?? BuildUnitCode(request.Name),
            CompanyId = companyId,
            IsDeleted = false
        };
        await _uow.Units.AddAsync(unit);
        await _uow.SaveAsync();

        return new UnitContractDto
        {
            UnitCen = CenParser.Format(unit.Cen),
            Name = unit.Name,
            Abbreviation = unit.Abbreviation,
            IsActive = true
        };
    }

    public async Task<UnitContractDto> UpdateUnitAsync(string companyCen, string unitCen, CreateUnitContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var units = await _uow.Units.GetAllAsync(u => u.CompanyId == companyId && u.Cen == CenParser.ParseRequired(unitCen, "unidad"));
        var unit = units.FirstOrDefault()
            ?? throw new InventoryNotFoundException($"Unidad no encontrada: {unitCen}");

        unit.Name = request.Name;
        if (request.Abbreviation != null) unit.Abbreviation = request.Abbreviation;

        _uow.Units.Update(unit);
        await _uow.SaveAsync();

        return new UnitContractDto { UnitCen = CenParser.Format(unit.Cen), Name = unit.Name, Abbreviation = unit.Abbreviation, IsActive = !unit.IsDeleted };
    }

    private static string BuildUnitCode(string name)
    {
        var normalized = new string((name ?? string.Empty).Trim().ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
        if (string.IsNullOrWhiteSpace(normalized)) normalized = "UNIT";
        return normalized.Length > 12 ? normalized[..12] : normalized;
    }

    public async Task<List<WarehouseContractDto>> GetWarehousesAsync(string companyCen)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var warehouses = await _uow.Warehouses.GetAllAsync(w => w.CompanyId == companyId && !w.IsDeleted);
        return warehouses.Select(w => new WarehouseContractDto
        {
            WarehouseCen = CenParser.Format(w.Cen),
            Name = w.Name,
            IsActive = !w.IsDeleted
        }).ToList();
    }

    public async Task<WarehouseContractDto> CreateWarehouseAsync(string companyCen, CreateWarehouseContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var warehouse = new Warehouse
        {
            Cen = Guid.NewGuid(),
            Name = request.Name,
            CompanyId = companyId,
            IsDeleted = false
        };
        await _uow.Warehouses.AddAsync(warehouse);
        await _uow.SaveAsync();

        return new WarehouseContractDto
        {
            WarehouseCen = CenParser.Format(warehouse.Cen),
            Name = warehouse.Name,
            IsActive = true
        };
    }

    private static string GetStatus(Product p)
    {
        if (!p.IsActive) return "INACTIVE";
        return "ACTIVE";
    }

    private static ProductContractDto ToContractDto(Product p) => new()
    {
        ProductCen = CenParser.Format(p.Cen),
        Sku = p.Sku,
        Name = p.CoreProduct?.Name ?? p.Sku,
        Description = p.Description,
        CategoryCen = p.Category != null ? CenParser.Format(p.Category.Cen) : null,
        CategoryName = p.Category?.Name,
        UnitCen = p.Unit != null ? CenParser.Format(p.Unit.Cen) : null,
        UnitName = p.Unit?.Name,
        SalePrice = p.SellPrice,
        CostPrice = p.CurrentCost,
        ReorderLevel = p.ReorderLevel,
        Status = GetStatus(p),
        StationCode = p.StationCode
    };

    private async Task<int> GetDefaultCategoryIdAsync(int companyId)
    {
        var cats = await _uow.Categories.GetAllAsync(c => c.CompanyId == companyId && !c.IsDeleted);
        return cats.FirstOrDefault()?.Id
            ?? throw new InventoryException("No hay categorías disponibles para esta empresa.");
    }

    private async Task<int> GetDefaultUnitIdAsync(int companyId)
    {
        var units = await _uow.Units.GetAllAsync(u => u.CompanyId == companyId && !u.IsDeleted);
        return units.FirstOrDefault()?.Id
            ?? throw new InventoryException("No hay unidades disponibles para esta empresa.");
    }
}