using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Inventario.API.Application.DTOs;
using Microsoft.Extensions.Hosting;

namespace Inventario.API.Application.Services;

public class RestockBroadcaster : BackgroundService
{
    private readonly Channel<RestockEvent> _mainChannel;
    private readonly ConcurrentDictionary<Guid, Channel<RestockEvent>> _subscribers = new();

    public RestockBroadcaster(Channel<RestockEvent> mainChannel)
    {
        _mainChannel = mainChannel;
    }

    public Guid Subscribe(Channel<RestockEvent> clientChannel)
    {
        var id = Guid.NewGuid();
        _subscribers.TryAdd(id, clientChannel);
        return id;
    }

    public void Unsubscribe(Guid id)
    {
        _subscribers.TryRemove(id, out _);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var evento in _mainChannel.Reader.ReadAllAsync(stoppingToken))
            {
                foreach (var subscriber in _subscribers.Values)
                {
                    try
                    {
                        await subscriber.Writer.WriteAsync(evento, stoppingToken);
                    }
                    catch
                    {
                        // Ignore failed write to single client (e.g. closed/cancelled)
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Background service stopped
        }
    }
}
