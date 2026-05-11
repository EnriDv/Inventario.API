using Inventario.API.Application.DTOs;
using Inventario.API.Application.DTOs.Responses;

namespace Inventario.API.Application.Interfaces;

public interface ICompanyService
{
    Task<List<CompanyResponse>> GetActiveCompaniesAsync();
    Task<bool> ValidateCompanyAsync(int companyId);
}

public interface ILocationService
{
    Task<List<LocationResponse>> GetLocationsAsync(int companyId);
}

public interface ICatalogService
{
    // Products
    Task<List<ProductResponse>> GetProductsAsync(int companyId);
    Task<ProductResponse> GetProductAsync(int companyId, int productId);
    Task<ProductResponse> CreateProductAsync(int companyId, CreateProductRequest request);
    Task UpdateProductAsync(int companyId, int productId, CreateProductRequest request);
    Task DeleteProductAsync(int companyId, int productId);

    // Categories
    Task<List<GenericCatalogResponse>> GetCategoriesAsync(int companyId);
    Task<GenericCatalogResponse> CreateCategoryAsync(int companyId, CreateCategoryRequest request);

    // Warehouses
    Task<List<GenericCatalogResponse>> GetWarehousesAsync(int companyId);
    Task<GenericCatalogResponse> CreateWarehouseAsync(int companyId, CreateWarehouseRequest request);
}

public interface IInventoryService
{
    Task<DashboardResponse> GetDashboardAsync(int companyId);
    Task<List<ProductResponseDto>> GetProductsAsync(int companyId);
    Task<List<StockDetailResponse>> GetStockByWarehouseAsync(int companyId, int warehouseId);
    Task<List<StockDetailResponse>> GetStockByProductAsync(int companyId, int productId);
    Task<List<MovementResponseDto>> GetProductMovementsAsync(int companyId, int productId);
    Task AdjustStockAsync(int companyId, AdjustStockRequest request);
    
    Task<OperationDocumentResponse> CreateDocumentDraftAsync(int companyId, CreateOperationDocumentRequest request);
    Task ConfirmDocumentAsync(int companyId, int documentId);
    Task<List<OperationDocumentResponse>> GetDocumentsAsync(int companyId);
    Task<OperationDocumentResponse> GetDocumentAsync(int companyId, int documentId);
}