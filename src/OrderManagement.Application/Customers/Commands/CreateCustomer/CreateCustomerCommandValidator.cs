using FluentValidation;

namespace OrderManagement.Application.Customers.Commands.CreateCustomer;

/// <summary>
/// FluentValidation validator for CreateCustomerCommand.
/// Keeps validation rules co-located with the command (Single Responsibility).
/// </summary>
public sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Customer name is required.")
            .MaximumLength(200).WithMessage("Customer name must not exceed 200 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email address is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(320).WithMessage("Email must not exceed 320 characters.");

        // Profile fields are optional, but if provided they must be valid
        When(x => x.Address != null, () =>
        {
            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address cannot be blank if provided.")
                .MaximumLength(500).WithMessage("Address must not exceed 500 characters.");
        });

        When(x => x.PhoneNumber != null, () =>
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number cannot be blank if provided.")
                .MaximumLength(30).WithMessage("Phone number must not exceed 30 characters.");
        });
    }
}
