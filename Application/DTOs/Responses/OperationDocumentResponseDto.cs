namespace Inventario.API.Application.DTOs.Responses;

public class OperationDocumentResponseDto
{
    public int Id { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string OperationType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public List<OperationDocumentItemDto> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
}

public class OperationDocumentItemDto
{
    public int ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string? Notes { get; set; }
}
