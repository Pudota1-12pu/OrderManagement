using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Customers.Queries.GetCustomerById;

/// <summary>
/// Returns a fully hydrated CustomerDto including profile and orders.
/// Query handlers are read-only — no state changes, no SaveChanges call.
/// </summary>
public sealed class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetCustomerByIdQueryHandler> _logger;

    public GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetCustomerByIdQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Querying customer {CustomerId}", request.CustomerId);

        var customer = await _unitOfWork.Customers.GetByIdWithDetailsAsync(request.CustomerId, cancellationToken);

        if (customer is null)
        {
            _logger.LogWarning("Customer {CustomerId} not found", request.CustomerId);
            return null;
        }

        return new CustomerDto(
            customer.Id,
            customer.Name,
            customer.Email,
            customer.CreatedAt,
            customer.Profile is null ? null : new CustomerProfileDto(
                customer.Profile.Id,
                customer.Profile.Address,
                customer.Profile.PhoneNumber),
            customer.Orders.Select(o => new OrderDto(
                o.Id, o.CustomerId, o.OrderDate, o.TotalAmount, o.Status, o.CreatedAt))
                .ToList()
                .AsReadOnly());
    }
}
