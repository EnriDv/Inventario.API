namespace Inventario.API.Application.DTOs.Requests;

public class UpdateProductRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public string? StationCode { get; set; }
}
