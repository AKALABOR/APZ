namespace ArchPZ.Demo.Application.Orders.SolidDemo;

// Lab 3 (BEFORE): violates SRP (validation + persistence + email in one class)
// and DIP (instantiates concrete dependencies directly via 'new').
public sealed class OrderProcessorBeforeSolid
{
    private readonly List<string> _fakeDatabase = new();

    public Guid PlaceOrder(string customer, decimal total)
    {
        if (string.IsNullOrWhiteSpace(customer) || total <= 0)
            throw new ArgumentException("Invalid order data.");

        var id = Guid.NewGuid();
        _fakeDatabase.Add($"{id}:{customer}:{total}");

        var smtp = new DirectEmailClient();
        smtp.Send(customer, $"Order {id} confirmed");
        return id;
    }
}

public sealed class DirectEmailClient
{
    public void Send(string recipient, string body) { }
}
