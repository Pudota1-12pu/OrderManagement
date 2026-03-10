using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Common.Interfaces;

/// <summary>
/// Repository contract for Customer aggregate.
/// Accessed only through IUnitOfWork — never injected directly into handlers.
/// </summary>
public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Customer?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);
}
