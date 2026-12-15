using ArchPZ.Demo.Application.Events;
using ArchPZ.Demo.Application.Orders.Events;
using ArchPZ.Demo.Domain.Orders;

namespace ArchPZ.Demo.Application.Orders.CreateOrder;

public sealed class CreateOrderHandler
{
    private readonly IOrderRepository _repository;
    private readonly IEventBus _eventBus;

    public CreateOrderHandler(IOrderRepository repository, IEventBus eventBus)
    {
        _repository = repository;
        _eventBus = eventBus;
    }

    public async Task<Guid> HandleAsync(string customer, decimal total, CancellationToken ct)
    {
        var order = Order.Create(customer, total);
        await _repository.AddAsync(order, ct);
        await _eventBus.PublishAsync(new OrderCreated(order.Id, order.Customer, order.Total), ct);
        return order.Id;
    }
}
