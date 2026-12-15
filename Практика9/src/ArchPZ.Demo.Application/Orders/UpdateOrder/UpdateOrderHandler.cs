using ArchPZ.Demo.Application.Common;
using ArchPZ.Demo.Application.Orders.Dto;
using ArchPZ.Demo.Domain.Orders;
using Enyim.Caching;

namespace ArchPZ.Demo.Application.Orders.UpdateOrder;

public sealed record UpdateOrderTotalCommand(Guid OrderId, decimal NewTotal);

public sealed class UpdateOrderHandler
{
    private readonly IOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMemcachedClient _cache;

    public UpdateOrderHandler(
        IOrderRepository repository,
        IUnitOfWork unitOfWork,
        IMemcachedClient cache)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public async Task<OrderDto?> HandleAsync(UpdateOrderTotalCommand command, CancellationToken ct)
    {
        var order = await _repository.GetByIdAsync(new OrderId(command.OrderId), ct);
        if (order is null)
            return null;

        order.UpdateTotal(command.NewTotal);
        await _repository.UpdateAsync(order, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        try
        {
            await _cache.RemoveAsync($"order:{order.Id.Value}");
        }
        catch
        {
            // Entry expires after TTL if cache node is unreachable
        }

        return order.ToDto();
    }
}
