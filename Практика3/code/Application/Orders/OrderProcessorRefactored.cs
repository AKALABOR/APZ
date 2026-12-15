namespace ArchPZ.Demo.Application.Orders;

public interface INotificationSender
{
    Task NotifyOrderPlacedAsync(Guid orderId, string customer, CancellationToken ct);
}

public sealed class EmailNotificationSender : INotificationSender
{
    public Task NotifyOrderPlacedAsync(Guid orderId, string customer, CancellationToken ct)
    {
        return Task.CompletedTask;
    }
}

public sealed class PlaceOrderUseCase
{
    private readonly IOrderRepository _repository;
    private readonly INotificationSender _notifier;

    public PlaceOrderUseCase(IOrderRepository repository, INotificationSender notifier)
    {
        _repository = repository;
        _notifier = notifier;
    }

    public async Task<Guid> ExecuteAsync(string customer, decimal total, CancellationToken ct)
    {
        var order = Domain.Orders.Order.Create(customer, total);
        await _repository.AddAsync(order, ct);
        await _notifier.NotifyOrderPlacedAsync(order.Id, order.Customer, ct);
        return order.Id;
    }
}
