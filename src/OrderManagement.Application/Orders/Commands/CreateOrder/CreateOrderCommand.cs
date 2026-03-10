using MediatR;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

/// <summary>
/// Command to place a new order for an existing customer.
/// </summary>
public record CreateOrderCommand(
    int CustomerId,
    DateTime OrderDate,
    decimal TotalAmount) : IRequest<int>;
