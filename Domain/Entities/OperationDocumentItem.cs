namespace Inventario.API.Domain.Entities;

public class OperationDocumentItem
{
    public int Id { get; set; }
    public int DocumentId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual OperationDocument Document { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}