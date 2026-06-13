namespace Inventario.API.Application.DTOs;

public record RestockEvent(string CompanyCen, string Producto, decimal Cantidad);
