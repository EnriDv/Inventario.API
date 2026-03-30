namespace Inventario.API.Domain.Entities;

public class Movement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int LocationId { get; set; }
    public int WarehouseId { get; set; }
    public int ProductId { get; set; }
    public int MovementTypeId { get; set; }
    public decimal Quantity { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;
    public virtual Location Location { get; set; } = null!;
    public virtual Warehouse Warehouse { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
    public virtual MovementType MovementType { get; set; } = null!;
}