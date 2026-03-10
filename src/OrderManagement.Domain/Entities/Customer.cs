using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.Entities;

/// <summary>
/// Customer is the Aggregate Root.
/// All access to Orders and CustomerProfile flows through this aggregate.
/// Encapsulates domain rules: e.g. order count constraints, profile uniqueness.
/// </summary>
public class Customer : BaseEntity
{
    private readonly List<Order> _orders = new();

    public string Name { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }

    // Navigation: one-to-one
    public CustomerProfile? Profile { get; private set; }

    // Navigation: one-to-many (exposed as read-only)
    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

    // Required by EF Core
    private Customer() { }

    public Customer(string name, string email)
    {
        SetName(name);
        SetEmail(email);
        CreatedAt = DateTime.UtcNow;
    }

    // ── Domain behaviour ────────────────────────────────────────────────────

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Customer name cannot be empty.");
        Name = name.Trim();
    }

    public void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Customer email cannot be empty.");
        Email = email.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Factory method kept on the aggregate to keep construction logic within the domain.
    /// </summary>
    public Order PlaceOrder(DateTime orderDate, decimal totalAmount)
    {
        if (totalAmount <= 0)
            throw new DomainException("Order total must be greater than zero.");

        var order = new Order(this, orderDate, totalAmount);
        _orders.Add(order);
        return order;
    }

    public void SetProfile(string address, string phoneNumber)
    {
        Profile = new CustomerProfile(this, address, phoneNumber);
    }
}
