using System.ComponentModel.DataAnnotations;

namespace Inventario.API.Application.DTOs;

// ──────────────────────────────────────────
// PRODUCTS
// ──────────────────────────────────────────
public class CreateProductContractRequest
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Sku { get; set; }
    public string? Description { get; set; }
    public string? CategoryCen { get; set; }
    public string? UnitCen { get; set; }
    public decimal Price { get; set; } = 0;
    public decimal Cost { get; set; } = 0;
    public bool TrackStock { get; set; } = true;
    public string? StationCode { get; set; }
}

public class UpdateProductContractRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? CategoryCen { get; set; }
    public string? UnitCen { get; set; }
    public decimal? Price { get; set; }
    public decimal? Cost { get; set; }
    public string? StationCode { get; set; }
}

public class UpdateProductStatusContractRequest
{
    /// <summary>active | inactive | out_of_stock</summary>
    [Required] public string Status { get; set; } = string.Empty;
}

// ──────────────────────────────────────────
// CATEGORIES
// ──────────────────────────────────────────
public class CreateCategoryContractRequest
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
}

// ──────────────────────────────────────────
// UNITS
// ──────────────────────────────────────────
public class CreateUnitContractRequest
{
    [Required] public string Code { get; set; } = string.Empty;
    [Required] public string Name { get; set; } = string.Empty;
    public string? Abbreviation { get; set; }
}

// ──────────────────────────────────────────
// WAREHOUSES
// ──────────────────────────────────────────
public class CreateWarehouseContractRequest
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    /// <summary>CEN de la location a la que pertenece el almacén</summary>
    public string? LocationCen { get; set; }
}

// ──────────────────────────────────────────
// STOCK
// ──────────────────────────────────────────
public class StockAdjustmentContractRequest
{
    [Required] public string ProductCen { get; set; } = string.Empty;
    [Required] public string WarehouseCen { get; set; } = string.Empty;
    /// <summary>IN | OUT | ADJUSTMENT</summary>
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
    [Required, MinLength(1)] public List<StockItemRequest> Items { get; set; } = new();
}

public class ConsumeStockContractRequest
{
    [Required, MinLength(1)] public List<StockItemRequest> Items { get; set; } = new();
    public string? Reference { get; set; }
}

public class IncreaseStockContractRequest
{
    [Required, MinLength(1)] public List<StockItemWithWarehouseRequest> Items { get; set; } = new();
    public string? Reference { get; set; }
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

// ──────────────────────────────────────────
// DOCUMENTS
// ──────────────────────────────────────────
public class CreateInventoryDocumentContractRequest
{
    /// <summary>ENTRY | EXIT | ADJUSTMENT</summary>
    [Required] public string DocumentType { get; set; } = string.Empty;
    [Required] public string WarehouseCen { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? ExternalReference { get; set; }

    [Required, MinLength(1)]
    public List<InventoryDocumentLineContractRequest> Lines { get; set; } = new();

    public List<DocumentItemContractRequest> Items
    {
        get => Lines.Select(l => new DocumentItemContractRequest
        {
            ProductCen = l.ProductCen,
            Quantity = l.Quantity,
            Notes = null
        }).ToList();
        set => Lines = value.Select(i => new InventoryDocumentLineContractRequest
        {
            ProductCen = i.ProductCen,
            Quantity = i.Quantity
        }).ToList();
    }
}

public class InventoryDocumentLineContractRequest
{
    [Required] public string ProductCen { get; set; } = string.Empty;
    [Required, Range(0.001, double.MaxValue)] public decimal Quantity { get; set; }
    public decimal? UnitCost { get; set; }
}

public class DocumentItemContractRequest
{
    [Required] public string ProductCen { get; set; } = string.Empty;
    [Required, Range(0.001, double.MaxValue)] public decimal Quantity { get; set; }
    public string? Notes { get; set; }
}

// ──────────────────────────────────────────
// LEGACY — kept for backward-compat internal use
// ──────────────────────────────────────────
/// <summary>Used internally by InventoryService. Not exposed in contract v1.</summary>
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

/// <summary>Used internally by InventoryService.ConfirmDocument</summary>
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