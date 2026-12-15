namespace ArchPZ.Demo.Application.Orders.Events;

public sealed record OrderCreated(Guid OrderId, string Customer, decimal Total);
