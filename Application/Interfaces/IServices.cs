using Inventario.API.Application.DTOs;

namespace Inventario.API.Application.Interfaces;

public interface ICompanyService
{
    Task<List<CompanyContractDto>> GetAllAsync();
    Task<CompanyLookupContractDto?> GetByCenAsync(string companyCen);
    Task<List<CompanyResponse>> GetActiveCompaniesAsync();
    Task<bool> ValidateCompanyAsync(int companyId);
}

public interface ILocationService
{
    Task<List<LocationResponse>> GetLocationsAsync(int companyId);
    Task<List<LocationResponse>> GetLocationsByCompanyCenAsync(string companyCen);
}

public interface ICatalogService
{
    Task<List<ProductContractDto>> GetProductsAsync(string companyCen, string? search = null, string? categoryCen = null, string? status = null);
    Task<List<ProductLookupContractDto>> GetProductLookupAsync(string companyCen, List<string> productCens);
    Task<List<SellableProductContractDto>> GetSellableProductsAsync(string companyCen, string? search = null, string? categoryCen = null, string? warehouseCen = null, bool onlyAvailable = true);
    Task<ProductContractDto> CreateProductAsync(string companyCen, CreateProductContractRequest request);
    Task<ProductContractDto> UpdateProductAsync(string companyCen, string productCen, UpdateProductContractRequest request);
    Task<ProductContractDto> UpdateProductStatusAsync(string companyCen, string productCen, UpdateProductStatusContractRequest request);

    Task<List<CategoryContractDto>> GetCategoriesAsync(string companyCen);
    Task<CategoryContractDto> CreateCategoryAsync(string companyCen, CreateCategoryContractRequest request);
    Task<CategoryContractDto> UpdateCategoryAsync(string companyCen, string categoryCen, CreateCategoryContractRequest request);

    Task<List<UnitContractDto>> GetUnitsAsync(string companyCen);
    Task<UnitContractDto> CreateUnitAsync(string companyCen, CreateUnitContractRequest request);
    Task<UnitContractDto> UpdateUnitAsync(string companyCen, string unitCen, CreateUnitContractRequest request);

    Task<List<WarehouseContractDto>> GetWarehousesAsync(string companyCen);
    Task<WarehouseContractDto> CreateWarehouseAsync(string companyCen, CreateWarehouseContractRequest request);
}

public interface IInventoryService
{
    Task<InventoryDashboardContractDto> GetDashboardAsync(string companyCen);

    Task<List<StockContractDto>> GetStockAsync(string companyCen, string? warehouseCen = null, string? productCen = null);
    Task<StockValidationContractResponse> ValidateStockAsync(string companyCen, ValidateStockContractRequest request);
    Task<StockConsumeContractResponse> ConsumeStockAsync(string companyCen, ConsumeStockContractRequest request);
    Task IncreaseStockAsync(string companyCen, IncreaseStockContractRequest request);
    Task AdjustStockAsync(string companyCen, StockAdjustmentContractRequest request);
    Task<InventoryAdjustmentContractResponse> CreateStockAdjustmentAsync(string companyCen, InventoryAdjustmentContractRequest request);

    Task<List<KardexMovementContractDto>> GetKardexAsync(string companyCen, string productCen, string? warehouseCen = null, DateTime? from = null, DateTime? to = null);

    Task<List<InventoryDocumentContractDto>> GetDocumentsAsync(string companyCen, string? documentType = null, DateTime? from = null, DateTime? to = null);
    Task<InventoryDocumentContractDto> CreateDocumentAsync(string companyCen, CreateInventoryDocumentContractRequest request);

    Task AdjustStockInternalAsync(int companyId, AdjustStockRequest request);
}