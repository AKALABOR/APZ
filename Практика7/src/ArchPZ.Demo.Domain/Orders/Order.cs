using ArchPZ.Demo.Domain.Common;

namespace ArchPZ.Demo.Domain.Orders;

public sealed class Order
{
    public OrderId Id { get; private set; }
    public string Customer { get; private set; }
    public decimal Total { get; private set; }

    private Order(OrderId id, string customer, decimal total)
    {
        Id = id;
        Customer = customer;
        Total = total;
    }

    public static Order Create(string customer, decimal total)
    {
        if (string.IsNullOrWhiteSpace(customer))
            throw new DomainException("Customer name cannot be empty.");
        if (total <= 0)
            throw new DomainException("Order total must be positive.");

        return new Order(OrderId.New(), customer.Trim(), total);
    }

    public static Order Rehydrate(OrderId id, string customer, decimal total) =>
        new(id, customer, total);

    public void UpdateTotal(decimal newTotal)
    {
        if (newTotal <= 0)
            throw new DomainException("Order total must be positive.");

        Total = newTotal;
    }
}
