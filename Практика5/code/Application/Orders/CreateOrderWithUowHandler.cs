using ArchPZ.Demo.Application.Common;
using ArchPZ.Demo.Domain.Orders;

namespace ArchPZ.Demo.Application.Orders;

public sealed class CreateOrderWithUowHandler
{
    private readonly IOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderWithUowHandler(IOrderRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(string customer, decimal total, CancellationToken ct)
    {
        var order = Order.Create(customer, total);
        await _repository.AddAsync(order, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return order.Id;
    }
}
