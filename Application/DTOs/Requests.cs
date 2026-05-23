using System.ComponentModel.DataAnnotations;

namespace Inventario.API.Application.DTOs;

public class CreateProductContractRequest
{
    public string? Sku { get; set; }
    [Required] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CategoryCen { get; set; }
    public string? UnitCen { get; set; }
    public decimal SalePrice { get; set; } = 0;
    public decimal CostPrice { get; set; } = 0;
    public decimal ReorderLevel { get; set; } = 0;
    public string? StationCode { get; set; }
}

public class UpdateProductContractRequest
{
    public string? Sku { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? CategoryCen { get; set; }
    public string? UnitCen { get; set; }
    public decimal? SalePrice { get; set; }
    public decimal? CostPrice { get; set; }
    public decimal? ReorderLevel { get; set; }
    public string? StationCode { get; set; }
}

public class UpdateProductStatusContractRequest
{
    [Required] public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public class ProductLookupContractRequest
{
    [Required, MinLength(1)] public List<string> ProductCens { get; set; } = new();
}

public class CreateCategoryContractRequest
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
}
public class CreateUnitContractRequest
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Abbreviation { get; set; }
}
public class CreateWarehouseContractRequest
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public string? LocationCen { get; set; }
}
public class StockAdjustmentContractRequest
{
    [Required] public string ProductCen { get; set; } = string.Empty;
    [Required] public string WarehouseCen { get; set; } = string.Empty;
    [Required] public string MovementType { get; set; } = string.Empty;
    [Required, Range(0.001, double.MaxValue)] public decimal Quantity { get; set; }
    public string? Reason { get; set; }
    public string? Reference { get; set; }
}

public class InventoryAdjustmentContractRequest
{
    [Required] public string WarehouseCen { get; set; } = string.Empty;
    public string? Reason { get; set; }
    [Required, MinLength(1)] public List<InventoryAdjustmentLineContractRequest> Lines { get; set; } = new();
}

public class InventoryAdjustmentLineContractRequest
{
    [Required] public string ProductCen { get; set; } = string.Empty;
    [Required, Range(0.001, double.MaxValue)] public decimal Quantity { get; set; }
    [Required] public string AdjustmentType { get; set; } = string.Empty;
}

public class ValidateStockContractRequest
{
    public string? WarehouseCen { get; set; }
    public string? Source { get; set; }
    public string? ReferenceCen { get; set; }
    [Required, MinLength(1)] public List<StockItemRequest> Items { get; set; } = new();
}

public class ConsumeStockContractRequest
{
    public string? WarehouseCen { get; set; }
    public string? Source { get; set; }
    public string? ReferenceCen { get; set; }
    public string? Reason { get; set; }
    [Required, MinLength(1)] public List<StockItemRequest> Items { get; set; } = new();

    public string? Reference => ReferenceCen;
}

public class IncreaseStockContractRequest
{
    [Required] public string WarehouseCen { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? ReferenceCen { get; set; }
    public string? Reason { get; set; }
    [Required, MinLength(1)] public List<StockItemWithWarehouseRequest> Items { get; set; } = new();

    public string? Reference => ReferenceCen;
}

public class StockItemRequest
{
    [Required] public string ProductCen { get; set; } = string.Empty;
    [Required, Range(0.001, double.MaxValue)] public decimal Quantity { get; set; }
    public string? WarehouseCen { get; set; }
}

public class StockItemWithWarehouseRequest
{
    [Required] public string ProductCen { get; set; } = string.Empty;
    [Required] public string WarehouseCen { get; set; } = string.Empty;
    [Required, Range(0.001, double.MaxValue)] public decimal Quantity { get; set; }
}

public class CreateInventoryDocumentContractRequest
{
    [Required] public string DocumentType { get; set; } = string.Empty;
    [Required] public string WarehouseCen { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? ExternalReference { get; set; }
    [Required, MinLength(1)] public List<InventoryDocumentLineContractRequest> Lines { get; set; } = new();
}

public class InventoryDocumentLineContractRequest
{
    [Required] public string ProductCen { get; set; } = string.Empty;
    [Required, Range(0.001, double.MaxValue)] public decimal Quantity { get; set; }
    public decimal? UnitCost { get; set; }
}

public class AdjustStockRequest
{
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public DateTime? Date { get; set; } = DateTime.UtcNow;
}

public class CreateOperationDocumentRequest
{
    public int LocationId { get; set; }
    public int WarehouseId { get; set; }
    public string OperationType { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public DateTime? Date { get; set; } = DateTime.UtcNow;
    public List<OperationItemRequest> Items { get; set; } = new();
}

public class OperationItemRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public string? Notes { get; set; }
}

public class DocumentItemContractRequest
{
    [Required] public string ProductCen { get; set; } = string.Empty;
    [Required, Range(0.001, double.MaxValue)] public decimal Quantity { get; set; }
    public string? Notes { get; set; }
}