using ArchPZ.Demo.Application.Events;
using ArchPZ.Demo.Application.Orders.Events;
using Microsoft.Extensions.Logging;

namespace ArchPZ.Demo.Application.Notifications;

public interface INotificationSender
{
    Task NotifyOrderPlacedAsync(Guid orderId, string customer, CancellationToken ct);
}

public sealed class LoggingNotificationSender : INotificationSender
{
    private readonly ILogger<LoggingNotificationSender> _logger;

    public LoggingNotificationSender(ILogger<LoggingNotificationSender> logger) => _logger = logger;

    public Task NotifyOrderPlacedAsync(Guid orderId, string customer, CancellationToken ct)
    {
        _logger.LogInformation("Notification queued for order {OrderId}, customer {Customer}.", orderId, customer);
        return Task.CompletedTask;
    }
}

public sealed class OrderCreatedNotificationHandler : IEventHandler<OrderCreated>
{
    private readonly INotificationSender _sender;

    public OrderCreatedNotificationHandler(INotificationSender sender) => _sender = sender;

    public Task HandleAsync(OrderCreated evt, CancellationToken ct) =>
        _sender.NotifyOrderPlacedAsync(evt.OrderId, evt.Customer, ct);
}
