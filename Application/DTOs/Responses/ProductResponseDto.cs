namespace Inventario.API.Application.DTOs.Responses;

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int? UnitMeasureId { get; set; }
    public string? UnitMeasureName { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public bool IsOutOfStock { get; set; }
    public string? StationCode { get; set; }
    public DateTime CreatedAt { get; set; }
}
