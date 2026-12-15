using ArchPZ.Demo.Domain.Orders;

namespace ArchPZ.Demo.Application.Orders;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct);
    Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct);
    Task UpdateAsync(Order order, CancellationToken ct);
}
