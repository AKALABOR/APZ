namespace ArchPZ.Demo.Domain.Contexts;

// Bounded Context: Billing (financial attributes only)
public sealed record BillingCustomer(Guid CustomerId, string BillingAddress, decimal OpenBalance);

// Bounded Context: Marketing (engagement attributes only)
public sealed record MarketingCustomer(Guid CustomerId, string PreferredChannel, IReadOnlyList<string> RecentProducts);

// Explicit integration contract between Order Management and Billing
public sealed record OrderInvoiceContract(Guid OrderId, string Customer, decimal AmountDue);
