using MediatR;

namespace OrderManagement.Application.Customers.Commands.CreateCustomer;

/// <summary>
/// Command: intent to create a new customer with an optional profile.
/// Commands are write-side of CQRS — they change state and return a result.
/// </summary>
public record CreateCustomerCommand(
    string Name,
    string Email,
    string? Address,
    string? PhoneNumber) : IRequest<int>;
