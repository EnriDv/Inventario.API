namespace Inventario.API.Application.DTOs.Requests;

public class UpdateProductStatusRequest
{
    public required string Status { get; set; }
    public string? Reason { get; set; }
}
