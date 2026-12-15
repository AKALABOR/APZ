using ArchPZ.Demo.Domain.Orders;

namespace ArchPZ.Demo.Application.Orders.Dto;

public sealed record OrderDto(Guid Id, string Customer, decimal Total);

public static class OrderMappingExtensions
{
    public static OrderDto ToDto(this Order order) =>
        new(order.Id.Value, order.Customer, order.Total);
}
