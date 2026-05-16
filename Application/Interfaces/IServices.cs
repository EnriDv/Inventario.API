using Inventario.API.Application.DTOs;

namespace Inventario.API.Application.Interfaces;

// ──────────────────────────────────────────
// COMPANIES
// ──────────────────────────────────────────
public interface ICompanyService
{
    Task<List<CompanyContractDto>> GetAllAsync();
    Task<CompanyLookupContractDto?> GetByCenAsync(string companyCen);
    // Legacy
    Task<List<CompanyResponse>> GetActiveCompaniesAsync();
    Task<bool> ValidateCompanyAsync(int companyId);
}

// ──────────────────────────────────────────
// LOCATIONS (internal only — not in contract v1)
// ──────────────────────────────────────────
public interface ILocationService
{
    Task<List<LocationResponse>> GetLocationsAsync(int companyId);
}

// ──────────────────────────────────────────
// CATALOG
// ──────────────────────────────────────────
public interface ICatalogService
{
    // Products
    Task<List<ProductContractDto>> GetProductsAsync(string companyCen, string? search = null, string? categoryCen = null, string? status = null);
    Task<ProductContractDto?> GetProductByCenAsync(string companyCen, string productCen);
    Task<List<ProductLookupContractDto>> GetProductLookupAsync(string companyCen, string? search = null);
    Task<List<SellableProductContractDto>> GetSellableProductsAsync(string companyCen, string? search = null, string? categoryCen = null, string? warehouseCen = null, bool onlyAvailable = true);
    Task<ProductContractDto> CreateProductAsync(string companyCen, CreateProductContractRequest request);
    Task<ProductContractDto> UpdateProductAsync(string companyCen, string productCen, UpdateProductContractRequest request);
    Task<ProductContractDto> UpdateProductStatusAsync(string companyCen, string productCen, UpdateProductStatusContractRequest request);

    // Categories
    Task<List<CategoryContractDto>> GetCategoriesAsync(string companyCen);
    Task<CategoryContractDto> CreateCategoryAsync(string companyCen, CreateCategoryContractRequest request);
    Task<CategoryContractDto> UpdateCategoryAsync(string companyCen, string categoryCen, CreateCategoryContractRequest request);

    // Units
    Task<List<UnitContractDto>> GetUnitsAsync(string companyCen);
    Task<UnitContractDto> CreateUnitAsync(string companyCen, CreateUnitContractRequest request);
    Task<UnitContractDto> UpdateUnitAsync(string companyCen, string unitCen, CreateUnitContractRequest request);

    // Warehouses
    Task<List<WarehouseContractDto>> GetWarehousesAsync(string companyCen);
    Task<WarehouseContractDto> CreateWarehouseAsync(string companyCen, CreateWarehouseContractRequest request);
}

// ──────────────────────────────────────────
// INVENTORY (Stock + Documents + Kardex)
// ──────────────────────────────────────────
public interface IInventoryService
{
    // Dashboard
    Task<InventoryDashboardContractDto> GetDashboardAsync(string companyCen);

    // Stock
    Task<List<StockContractDto>> GetStockAsync(string companyCen, string? warehouseCen = null, string? productCen = null);
    Task<StockValidationResultDto> ValidateStockAsync(string companyCen, ValidateStockContractRequest request);
    Task ConsumeStockAsync(string companyCen, ConsumeStockContractRequest request);
    Task IncreaseStockAsync(string companyCen, IncreaseStockContractRequest request);
    Task AdjustStockAsync(string companyCen, StockAdjustmentContractRequest request);
    Task<InventoryAdjustmentContractResponse> CreateStockAdjustmentAsync(string companyCen, InventoryAdjustmentContractRequest request);

    // Kardex
    Task<List<KardexMovementContractDto>> GetKardexAsync(string companyCen, string productCen, string? warehouseCen = null, DateTime? from = null, DateTime? to = null);

    // Documents
    Task<List<InventoryDocumentContractDto>> GetDocumentsAsync(string companyCen, string? documentType = null, DateTime? from = null, DateTime? to = null);
    Task<InventoryDocumentContractDto> CreateDocumentAsync(string companyCen, CreateInventoryDocumentContractRequest request);

    // Internal helpers (used by other services)
    Task AdjustStockInternalAsync(int companyId, AdjustStockRequest request);
}