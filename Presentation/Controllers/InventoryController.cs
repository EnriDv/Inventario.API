using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Inventario.API.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.API.Presentation.Controllers;


[ApiController]
[Route("api/inventory/companies/{companyCen}")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventory;
    private readonly RestockBroadcaster _broadcaster;

    public InventoryController(IInventoryService inventory, RestockBroadcaster broadcaster)
    {
        _inventory = inventory;
        _broadcaster = broadcaster;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(string companyCen)
        => Ok(await _inventory.GetDashboardAsync(companyCen));

    [HttpGet("stock")]
    public async Task<IActionResult> GetStock(
        string companyCen,
        [FromQuery] string? warehouseCen = null,
        [FromQuery] string? productCen = null)
        => Ok(await _inventory.GetStockAsync(companyCen, warehouseCen, productCen));

    [HttpPost("stock/validate")]
    public async Task<IActionResult> ValidateStock(string companyCen, [FromBody] ValidateStockContractRequest request)
        => Ok(await _inventory.ValidateStockAsync(companyCen, request));

    [HttpPost("stock/consume")]
    public async Task<IActionResult> ConsumeStock(string companyCen, [FromBody] ConsumeStockContractRequest request)
    {
        var result = await _inventory.ConsumeStockAsync(companyCen, request);
        return Ok(result);
    }

    [HttpPost("stock/increase")]
    public async Task<IActionResult> IncreaseStock(string companyCen, [FromBody] IncreaseStockContractRequest request)
    {
        await _inventory.IncreaseStockAsync(companyCen, request);
        return Ok(new { message = "Stock incrementado exitosamente" });
    }

    [HttpPost("stock/adjustments")]
    public async Task<IActionResult> AdjustStock(string companyCen, [FromBody] InventoryAdjustmentContractRequest request)
    {
        var result = await _inventory.CreateStockAdjustmentAsync(companyCen, request);
        return CreatedAtAction(nameof(GetStock), new { companyCen }, result);
    }

    [HttpGet("restock-events")]
    public async Task StreamRestockEvents(string companyCen, CancellationToken ct)
    {
        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["Connection"] = "keep-alive";

        var clientChannel = System.Threading.Channels.Channel.CreateUnbounded<RestockEvent>();
        var subscriptionId = _broadcaster.Subscribe(clientChannel);

        try
        {
            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            };

            await foreach (var evento in clientChannel.Reader.ReadAllAsync(ct))
            {
                if (string.Equals(evento.CompanyCen, companyCen, StringComparison.OrdinalIgnoreCase))
                {
                    await Response.WriteAsync($"data: {System.Text.Json.JsonSerializer.Serialize(evento, options)}\n\n", cancellationToken: ct);
                    await Response.Body.FlushAsync(ct);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Client disconnected
        }
        finally
        {
            _broadcaster.Unsubscribe(subscriptionId);
        }
    }
}