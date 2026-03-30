namespace Inventario.API.Domain.Entities;

public class Warehouse
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int LocationId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;
    public virtual Location Location { get; set; } = null!;
    public virtual ICollection<WarehouseLocation> SubLocations { get; set; } = new List<WarehouseLocation>();
    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}