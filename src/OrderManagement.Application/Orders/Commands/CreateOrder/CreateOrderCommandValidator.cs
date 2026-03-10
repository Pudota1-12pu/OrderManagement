using FluentValidation;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

/// <summary>
/// Validates the CreateOrderCommand before it reaches the handler.
/// Note: "Customer must exist" is a business rule validated IN the handler
/// (requires DB access), not here — validators are for structural validation.
/// </summary>
public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("A valid CustomerId is required.");

        RuleFor(x => x.OrderDate)
            .NotEmpty().WithMessage("Order date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow.AddDays(1))
            .WithMessage("Order date cannot be in the future.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("Order total must be greater than zero.");
    }
}
