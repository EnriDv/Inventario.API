namespace Inventario.API.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public int? UnitMeasureId { get; set; }
    public decimal Price { get; set; }
    public decimal Cost { get; set; }
    public bool TrackStock { get; set; } = true;
    public bool IsOutOfStock { get; set; } = false;
    public bool Active { get; set; } = true;
    public string? StationCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;
    public virtual Category? Category { get; set; }
    public virtual UnitsMeasure? UnitMeasure { get; set; }
    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}