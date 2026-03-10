using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

/// <summary>
/// Handles CreateOrderCommand.
/// Enforces the business rule: "Customer must exist before creating an order."
/// Delegates order construction to the Customer aggregate (domain rule enforcement).
/// </summary>
public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateOrderCommandHandler> _logger;

    public CreateOrderCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateOrderCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating order for customer {CustomerId}", request.CustomerId);

        // Business rule: customer must exist
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
            throw new DomainException($"Customer with ID {request.CustomerId} does not exist.");

        // Domain logic lives on the aggregate — not in the handler
        var order = customer.PlaceOrder(request.OrderDate, request.TotalAmount);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Order {OrderId} placed for customer {CustomerId}", order.Id, customer.Id);

        return order.Id;
    }
}
