using System.Text.Json;
using ArchPZ.Demo.Application.Orders.Dto;
using Enyim.Caching;

namespace ArchPZ.Demo.Application.Orders;

public sealed class OrderQueryService
{
    private readonly IMemcachedClient _cache;
    private readonly IOrderRepository _repository;

    public OrderQueryService(IMemcachedClient cache, IOrderRepository repository)
    {
        _cache = cache;
        _repository = repository;
    }

    public async Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var cacheKey = $"order:{id}";

        try
        {
            var cached = await _cache.GetAsync<string>(cacheKey);
            if (cached.Success && !string.IsNullOrWhiteSpace(cached.Value))
            {
                return JsonSerializer.Deserialize<OrderDto>(cached.Value);
            }
        }
        catch
        {

        }

        var order = await _repository.GetByIdAsync(id, ct);
        if (order is null)
            return null;

        var dto = order.ToDto();

        try
        {
            await _cache.SetAsync(cacheKey, JsonSerializer.Serialize(dto), 60);
        }
        catch
        {

        }

        return dto;
    }

    public async Task InvalidateOrderAsync(Guid id)
    {
        try
        {
            await _cache.RemoveAsync($"order:{id}");
        }
        catch
        {

        }
    }
}
