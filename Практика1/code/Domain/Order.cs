namespace ArchPZ.Demo.Domain.Orders;

public sealed class Order
{
    public Guid Id { get; private set; }
    public string Customer { get; private set; }
    public decimal Total { get; private set; }

    private Order(Guid id, string customer, decimal total)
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

        return new Order(Guid.NewGuid(), customer.Trim(), total);
    }
}

public sealed class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
