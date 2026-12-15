using ArchPZ.Demo.Application.Orders;
using ArchPZ.Demo.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace ArchPZ.Demo.Infrastructure.Persistence;

public sealed class EfOrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;

    public EfOrderRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(Order order, CancellationToken ct)
    {
        var record = new OrderRecord
        {
            Id = order.Id.Value,
            Customer = order.Customer,
            Total = order.Total
        };
        await _db.Orders.AddAsync(record, ct);
    }

    public async Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct)
    {
        var record = await _db.Orders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id.Value, ct);
        return record is null
            ? null
            : Order.Rehydrate(new OrderId(record.Id), record.Customer, record.Total);
    }

    public async Task UpdateAsync(Order order, CancellationToken ct)
    {
        var record = await _db.Orders.FirstOrDefaultAsync(x => x.Id == order.Id.Value, ct);
        if (record is null)
            return;

        record.Customer = order.Customer;
        record.Total = order.Total;
    }
}
