using ArchPZ.Demo.Application.Events;
using ArchPZ.Demo.Application.Orders.Events;
using Microsoft.Extensions.Logging;

namespace ArchPZ.Demo.Application.Analytics;

public sealed class OrderCreatedAnalyticsHandler : IEventHandler<OrderCreated>
{
    private readonly ILogger<OrderCreatedAnalyticsHandler> _logger;

    public OrderCreatedAnalyticsHandler(ILogger<OrderCreatedAnalyticsHandler> logger) => _logger = logger;

    public Task HandleAsync(OrderCreated evt, CancellationToken ct)
    {
        _logger.LogInformation("Analytics recorded order {OrderId} with total {Total}.", evt.OrderId, evt.Total);
        return Task.CompletedTask;
    }
}
