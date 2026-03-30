using System.ComponentModel.DataAnnotations;

namespace Inventario.API.Application.DTOs;

public class CreateProductRequest
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Sku { get; set; }
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public int? UnitMeasureId { get; set; }
    
    // Regla aplicada: valor numérico por defecto = 0
    public decimal Price { get; set; } = 0;
    public decimal Cost { get; set; } = 0;
    public bool TrackStock { get; set; } = true;
}

public class CreateCategoryRequest
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
}

public class CreateWarehouseRequest
{
    [Required] public int LocationId { get; set; }
    [Required] public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
}

public class AdjustStockRequest
{
    [Required] public int ProductId { get; set; }
    [Required] public int WarehouseId { get; set; }
    [Required] public string MovementType { get; set; } = string.Empty; // IN, OUT, ADJUSTMENT
    public decimal Quantity { get; set; } = 0;
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    
    // Regla aplicada: Fecha por defecto = Hoy
    public DateTime? Date { get; set; } = DateTime.UtcNow; 
}

public class CreateOperationDocumentRequest
{
    [Required] public int LocationId { get; set; }
    [Required] public int WarehouseId { get; set; }
    [Required] public string OperationType { get; set; } = string.Empty; // ENTRY, EXIT
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public DateTime? Date { get; set; } = DateTime.UtcNow;

    [Required, MinLength(1)]
    public List<OperationItemRequest> Items { get; set; } = new();
}

public class OperationItemRequest
{
    [Required] public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 0;
    public string? Notes { get; set; }
}