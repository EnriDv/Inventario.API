namespace Inventario.API.Application.DTOs.Requests;

public class CreateProductRequest
{
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public int? UnitMeasureId { get; set; }
    public decimal Price { get; set; }
    public string? StationCode { get; set; }
}
