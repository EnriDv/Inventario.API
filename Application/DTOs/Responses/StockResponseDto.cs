namespace Inventario.API.Application.DTOs.Responses;

public class StockResponseDto
{
    public int ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal MinQuantity { get; set; }
    public decimal? MaxQuantity { get; set; }
}
