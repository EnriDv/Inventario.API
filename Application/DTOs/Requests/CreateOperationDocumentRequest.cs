namespace Inventario.API.Application.DTOs.Requests;

public class CreateOperationDocumentRequest
{
    public required string OperationType { get; set; }
    public required int WarehouseId { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public required List<OperationDocumentItemRequest> Items { get; set; }
}

public class OperationDocumentItemRequest
{
    public required int ProductId { get; set; }
    public required decimal Quantity { get; set; }
    public string? Notes { get; set; }
}
