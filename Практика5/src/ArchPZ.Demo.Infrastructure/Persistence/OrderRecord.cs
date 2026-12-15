namespace ArchPZ.Demo.Infrastructure.Persistence;

public sealed class OrderRecord
{
    public Guid Id { get; set; }
    public string Customer { get; set; } = string.Empty;
    public decimal Total { get; set; }
}
