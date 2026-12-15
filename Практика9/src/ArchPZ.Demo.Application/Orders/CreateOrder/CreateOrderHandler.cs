using ArchPZ.Demo.Application.Common;
using ArchPZ.Demo.Application.Events;
using ArchPZ.Demo.Application.Orders.Dto;
using ArchPZ.Demo.Application.Orders.Events;
using ArchPZ.Demo.Domain.Orders;

namespace ArchPZ.Demo.Application.Orders.CreateOrder;

public sealed class CreateOrderHandler
{
    private readonly IOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventBus _eventBus;

    public CreateOrderHandler(
        IOrderRepository repository,
        IUnitOfWork unitOfWork,
        IEventBus eventBus)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _eventBus = eventBus;
    }

    public async Task<OrderDto> HandleAsync(CreateOrderCommand command, CancellationToken ct)
    {
        var order = Order.Create(command.Customer, command.Total);

        await _repository.AddAsync(order, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        await _eventBus.PublishAsync(
            new OrderCreated(order.Id.Value, order.Customer, order.Total),
            ct);

        return order.ToDto();
    }
}
