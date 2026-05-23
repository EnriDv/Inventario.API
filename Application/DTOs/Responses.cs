using System.Text.Json.Serialization;

namespace Inventario.API.Application.DTOs;

public class CompanyContractDto
{
    public string CompanyCen { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class CompanyLookupContractDto
{
    public int CompanyId { get; set; }
    public string CompanyCen { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class InventoryDashboardContractDto
{
    public string CompanyCen { get; set; } = string.Empty;
    public int TotalProducts { get; set; }
    public decimal TotalStockQuantity { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
}

public class CategoryContractDto
{
    public string CategoryCen { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

public class UnitContractDto
{
    public string UnitCen { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Abbreviation { get; set; }
    public bool IsActive { get; set; }
}

public class WarehouseContractDto
{
    public string WarehouseCen { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class ProductContractDto
{
    public string ProductCen { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CategoryCen { get; set; }
    public string? CategoryName { get; set; }
    public string? UnitCen { get; set; }
    public string? UnitName { get; set; }
    public decimal SalePrice { get; set; }
    public decimal CostPrice { get; set; }
    public decimal ReorderLevel { get; set; }
    public string Status { get; set; } = "ACTIVE";
    public string? StationCode { get; set; }
}

public class SellableProductContractDto
{
    public string ProductCen { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal SalePrice { get; set; }
    public string? CategoryCen { get; set; }
    public string? CategoryName { get; set; }
    public string? UnitCen { get; set; }
    public string? StationCode { get; set; }
    public decimal AvailableQuantity { get; set; }
    public bool IsAvailable { get; set; }
}

public class ProductLookupContractDto
{
    public string ProductCen { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public string? CategoryCen { get; set; }
    public string? CategoryName { get; set; }
}

public class StockContractDto
{
    public string ProductCen { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string WarehouseCen { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public decimal AvailableQuantity { get; set; }
    public decimal ReservedQuantity { get; set; } = 0;
    public string UnitName { get; set; } = string.Empty;
    public decimal ReorderLevel { get; set; }
    public bool IsLowStock { get; set; }
}

public class StockValidationContractResponse
{
    public bool IsValid { get; set; }
    public List<StockRequirementContractDto> Requirements { get; set; } = new();
}

public class StockConsumeContractResponse
{
    public bool Success { get; set; }
    public string? DocumentCen { get; set; }
    public string? DocumentType { get; set; }
    public List<string> GeneratedMovementCens { get; set; } = new();
    public List<StockRequirementContractDto> Requirements { get; set; } = new();
}

public class StockRequirementContractDto
{
    public string ProductCen { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public string? WarehouseCen { get; set; }
    public decimal RequestedQuantity { get; set; }
    public decimal AvailableQuantity { get; set; }
    public decimal MissingQuantity { get; set; }
    public string? UnitName { get; set; }
    public string? Reason { get; set; }
}

public class KardexMovementContractDto
{
    public string MovementCen { get; set; } = string.Empty;
    public string? DocumentCen { get; set; }
    public string ProductCen { get; set; } = string.Empty;
    public string WarehouseCen { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal? UnitCost { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class InventoryAdjustmentContractResponse
{
    public string AdjustmentCen { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public List<GeneratedMovementContractDto> GeneratedMovements { get; set; } = new();
}

public class GeneratedMovementContractDto
{
    public string MovementCen { get; set; } = string.Empty;
    public string ProductCen { get; set; } = string.Empty;
    public string WarehouseCen { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string MovementType { get; set; } = string.Empty;
}

public class InventoryDocumentContractDto
{
    public string DocumentCen { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Title { get; set; }
    public DateTime CreatedAt { get; set; }
    public int TotalItems { get; set; }
    public List<string> GeneratedMovementCens { get; set; } = new();
}

public class DashboardResponse
{
    public int TotalProducts { get; set; }
    public decimal TotalStockValue { get; set; }
    public int LowStockAlerts { get; set; }
    public int OutOfStockAlerts { get; set; }
}

public class GenericCatalogResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public bool Active { get; set; }
}

public class ProductResponse
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Cost { get; set; }
    public bool IsOutOfStock { get; set; }
    public bool Active { get; set; }
}

public class StockDetailResponse
{
    public int ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
}

public class OperationDocumentResponse
{
    public int Id { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string OperationType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public int TotalItems { get; set; }
}

public class LocationResponse
{
    public string LocationCen { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool Active { get; set; }
}

public class CompanyResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public int? UnitId { get; set; }
    public decimal SalePrice { get; set; }
    public bool IsActive { get; set; }
    public string? StationCode { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class MovementResponseDto
{
    public int Id { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}