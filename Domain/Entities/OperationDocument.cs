namespace Inventario.API.Domain.Entities;

public class OperationDocument
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int LocationId { get; set; }
    public int WarehouseId { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string OperationType { get; set; } = string.Empty; // ENTRY, EXIT
    public string Status { get; set; } = "DRAFT"; // DRAFT, CONFIRMED, CANCELLED
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;
    public virtual Location Location { get; set; } = null!;
    public virtual Warehouse Warehouse { get; set; } = null!;
    public virtual ICollection<OperationDocumentItem> Items { get; set; } = new List<OperationDocumentItem>();
}