using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Orders.Queries.GetOrdersByCustomerId;

// ── Query ────────────────────────────────────────────────────────────────────

/// <summary>
/// Query to retrieve all orders for a given customer.
/// </summary>
public record GetOrdersByCustomerIdQuery(int CustomerId) : IRequest<IReadOnlyList<OrderDto>>;

// ── Handler ──────────────────────────────────────────────────────────────────

public sealed class GetOrdersByCustomerIdQueryHandler
    : IRequestHandler<GetOrdersByCustomerIdQuery, IReadOnlyList<OrderDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetOrdersByCustomerIdQueryHandler> _logger;

    public GetOrdersByCustomerIdQueryHandler(
        IUnitOfWork unitOfWork,
        ILogger<GetOrdersByCustomerIdQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IReadOnlyList<OrderDto>> Handle(
        GetOrdersByCustomerIdQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Fetching orders for customer {CustomerId}", request.CustomerId);

        // Verify customer existence (returns empty list if not found — intentional)
        var exists = await _unitOfWork.Customers.ExistsAsync(request.CustomerId, cancellationToken);
        if (!exists)
        {
            _logger.LogWarning("Customer {CustomerId} not found when querying orders", request.CustomerId);
            return Array.Empty<OrderDto>();
        }

        var orders = await _unitOfWork.Orders.GetByCustomerIdAsync(request.CustomerId, cancellationToken);

        return orders.Select(o => new OrderDto(
            o.Id, o.CustomerId, o.OrderDate, o.TotalAmount, o.Status, o.CreatedAt))
            .ToList()
            .AsReadOnly();
    }
}
