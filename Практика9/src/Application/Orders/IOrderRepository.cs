using Domain.Orders;

namespace Application.Orders;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct);
    Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct);
    Task UpdateAsync(Order order, CancellationToken ct);
}
