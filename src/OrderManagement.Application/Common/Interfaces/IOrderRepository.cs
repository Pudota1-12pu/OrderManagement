using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Common.Interfaces;

/// <summary>
/// Repository contract for Orders.
/// Accessed only through IUnitOfWork.
/// </summary>
public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default);
    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
