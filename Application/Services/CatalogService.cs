using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Domain.Exceptions;

namespace Inventario.API.Application.Services;

public class CatalogService : ICatalogService
{
    private readonly IUnitOfWork _uow;

    public CatalogService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    // --- PRODUCTS ---
    public async Task<List<ProductResponse>> GetProductsAsync(int companyId)
    {
        var products = await _uow.Products.GetAllAsync(p => p.CompanyId == companyId && p.Active, "Category");
        return products.Select(p => new ProductResponse
        {
            Id = p.Id,
            Sku = p.Sku ?? p.Code,
            Name = p.Name,
            CategoryName = p.Category?.Name ?? "Sin Categoría",
            Price = p.Price,
            Cost = p.Cost,
            IsOutOfStock = p.IsOutOfStock,
            Active = p.Active
        }).ToList();
    }

    public async Task<ProductResponse> GetProductAsync(int companyId, int productId)
    {
        var product = await _uow.Products.GetByIdAsync(productId);
        if (product == null || product.CompanyId != companyId)
            throw new InventoryException("Producto no encontrado");

        return new ProductResponse
        {
            Id = product.Id,
            Sku = product.Sku ?? product.Code,
            Name = product.Name,
            CategoryName = product.Category?.Name ?? "Sin Categoría",
            Price = product.Price,
            Cost = product.Cost,
            IsOutOfStock = product.IsOutOfStock,
            Active = product.Active
        };
    }

    public async Task<ProductResponse> CreateProductAsync(int companyId, CreateProductRequest request)
    {
        var product = new Product
        {
            CompanyId = companyId,
            Name = request.Name,
            Sku = request.Sku ?? $"SKU-{DateTime.UtcNow.Ticks}",
            Code = request.Sku ?? $"COD-{DateTime.UtcNow.Ticks}",
            Description = request.Description,
            CategoryId = request.CategoryId,
            UnitMeasureId = request.UnitMeasureId,
            Price = request.Price,
            Cost = request.Cost,
            TrackStock = request.TrackStock,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Active = true,
            IsOutOfStock = false
        };

        await _uow.Products.AddAsync(product);
        await _uow.SaveAsync();

        return new ProductResponse { Id = product.Id, Name = product.Name, Price = product.Price };
    }

    public async Task UpdateProductAsync(int companyId, int productId, CreateProductRequest request)
    {
        var product = await _uow.Products.GetByIdAsync(productId);
        if (product == null || product.CompanyId != companyId) 
            throw new InventoryException("Producto no encontrado");

        product.Name = request.Name;
        product.Sku = request.Sku ?? product.Sku;
        product.Description = request.Description;
        product.CategoryId = request.CategoryId;
        product.Price = request.Price;
        product.Cost = request.Cost;
        product.UpdatedAt = DateTime.UtcNow;

        _uow.Products.Update(product);
        await _uow.SaveAsync();
    }

    public async Task DeleteProductAsync(int companyId, int productId)
    {
        var product = await _uow.Products.GetByIdAsync(productId);
        if (product == null || product.CompanyId != companyId) 
            throw new InventoryException("Producto no encontrado");

        product.Active = false; // Soft delete
        product.UpdatedAt = DateTime.UtcNow;
        
        _uow.Products.Update(product);
        await _uow.SaveAsync();
    }

    // --- CATEGORIES ---
    public async Task<List<GenericCatalogResponse>> GetCategoriesAsync(int companyId)
    {
        var categories = await _uow.Categories.GetAllAsync(c => c.CompanyId == companyId && c.Active);
        return categories.Select(c => new GenericCatalogResponse { Id = c.Id, Name = c.Name, Code = c.Code, Active = c.Active }).ToList();
    }

    public async Task<GenericCatalogResponse> CreateCategoryAsync(int companyId, CreateCategoryRequest request)
    {
        var category = new Category 
        { 
            CompanyId = companyId, 
            Name = request.Name, 
            Code = request.Code ?? "", 
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Active = true
        };
        
        await _uow.Categories.AddAsync(category);
        await _uow.SaveAsync();
        
        return new GenericCatalogResponse { Id = category.Id, Name = category.Name };
    }

    // --- WAREHOUSES ---
    public async Task<List<GenericCatalogResponse>> GetWarehousesAsync(int companyId)
    {
        var warehouses = await _uow.Warehouses.GetAllAsync(w => w.CompanyId == companyId && w.Active);
        return warehouses.Select(w => new GenericCatalogResponse { Id = w.Id, Name = w.Name, Code = w.Code, Active = w.Active }).ToList();
    }

    public async Task<GenericCatalogResponse> CreateWarehouseAsync(int companyId, CreateWarehouseRequest request)
    {
        var warehouse = new Warehouse 
        { 
            CompanyId = companyId, 
            LocationId = request.LocationId, 
            Name = request.Name, 
            Code = request.Code ?? "", 
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Active = true
        };
        
        await _uow.Warehouses.AddAsync(warehouse);
        await _uow.SaveAsync();
        
        return new GenericCatalogResponse { Id = warehouse.Id, Name = warehouse.Name };
    }
}