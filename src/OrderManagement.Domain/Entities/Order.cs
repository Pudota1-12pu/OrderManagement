using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.Entities;

/// <summary>
/// Order entity — belongs to the Customer aggregate.
/// Cannot be instantiated outside the domain; use Customer.PlaceOrder().
/// </summary>
public class Order : BaseEntity
{
    public int CustomerId { get; private set; }
    public Customer Customer { get; private set; } = default!;

    public DateTime OrderDate { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string Status { get; private set; } = "Pending";
    public DateTime CreatedAt { get; private set; }

    // Required by EF Core
    private Order() { }

    internal Order(Customer customer, DateTime orderDate, decimal totalAmount)
    {
        Customer = customer;
        CustomerId = customer.Id;
        SetOrderDate(orderDate);
        SetTotalAmount(totalAmount);
        CreatedAt = DateTime.UtcNow;
    }

    public void SetOrderDate(DateTime orderDate)
    {
        if (orderDate == default)
            throw new DomainException("Order date must be a valid date.");
        OrderDate = orderDate;
    }

    public void SetTotalAmount(decimal totalAmount)
    {
        if (totalAmount <= 0)
            throw new DomainException("Total amount must be greater than zero.");
        TotalAmount = totalAmount;
    }

    public void UpdateStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
            throw new DomainException("Order status cannot be empty.");
        Status = status;
    }
}
