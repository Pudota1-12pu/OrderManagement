using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Persistence.Repositories;

/// <summary>
/// Concrete EF Core repository for Customers.
/// Leverages EF's change tracking — no manual tracking calls needed.
/// </summary>
public class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerRepository(ApplicationDbContext context) => _context = context;

    public async Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Customers.FindAsync(new object[] { id }, cancellationToken);

    /// <summary>Eager-loads Profile and Orders for the read-side query.</summary>
    public async Task<Customer?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Customers
            .Include(c => c.Profile)
            .Include(c => c.Orders)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Customers.AnyAsync(c => c.Id == id, cancellationToken);

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
        => await _context.Customers.AddAsync(customer, cancellationToken);
}
