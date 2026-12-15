using FluentValidation;

namespace ArchPZ.Demo.Application.Orders.CreateOrder;

public sealed record CreateOrderCommand(string Customer, decimal Total);

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.Customer)
            .NotEmpty().WithMessage("Customer is required.")
            .MinimumLength(2).WithMessage("Customer must be at least 2 characters.")
            .MaximumLength(64).WithMessage("Customer must be at most 64 characters.");

        RuleFor(x => x.Total)
            .GreaterThan(0).WithMessage("Total must be positive.")
            .LessThanOrEqualTo(1_000_000).WithMessage("Total exceeds maximum allowed limit.");

        // Semantic rule: high-value orders require a verified name of at least 4 characters
        RuleFor(x => x)
            .Must(cmd => !(cmd.Total > 100_000 && cmd.Customer.Trim().Length < 4))
            .WithMessage("High-value orders require a customer name of at least 4 characters.");
    }
}
