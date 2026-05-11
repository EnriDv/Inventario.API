namespace Inventario.API.Application.DTOs.Requests;

public class StockAdjustmentRequest
{
    public required int ProductId { get; set; }
    public required int WarehouseId { get; set; }
    public required string Type { get; set; }
    public required decimal Quantity { get; set; }
    public required string Reason { get; set; }
}
