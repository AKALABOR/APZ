using ArchPZ.Demo.Application.Notifications;
using ArchPZ.Demo.Domain.Orders;

namespace ArchPZ.Demo.Application.Orders.SolidDemo;

// Lab 3 (AFTER): satisfies SRP (coordinates order creation only)
// and DIP (depends on IOrderRepository and INotificationSender abstractions).
public sealed class PlaceOrderUseCaseAfterSolid
{
    private readonly IOrderRepository _repository;
    private readonly INotificationSender _notifier;

    public PlaceOrderUseCaseAfterSolid(IOrderRepository repository, INotificationSender notifier)
    {
        _repository = repository;
        _notifier = notifier;
    }

    public async Task<Guid> ExecuteAsync(string customer, decimal total, CancellationToken ct)
    {
        var order = Order.Create(customer, total);
        await _repository.AddAsync(order, ct);
        await _notifier.NotifyOrderPlacedAsync(order.Id.Value, order.Customer, ct);
        return order.Id.Value;
    }
}
