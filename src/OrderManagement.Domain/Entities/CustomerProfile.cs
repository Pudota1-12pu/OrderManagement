using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.Entities;

/// <summary>
/// CustomerProfile — one-to-one child of Customer.
/// Owned via the aggregate; never created in isolation.
/// </summary>
public class CustomerProfile : BaseEntity
{
    public int CustomerId { get; private set; }
    public Customer Customer { get; private set; } = default!;

    public string Address { get; private set; } = default!;
    public string PhoneNumber { get; private set; } = default!;

    // Required by EF Core
    private CustomerProfile() { }

    internal CustomerProfile(Customer customer, string address, string phoneNumber)
    {
        Customer = customer;
        CustomerId = customer.Id;
        SetAddress(address);
        SetPhoneNumber(phoneNumber);
    }

    public void SetAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new DomainException("Address cannot be empty.");
        Address = address.Trim();
    }

    public void SetPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new DomainException("Phone number cannot be empty.");
        PhoneNumber = phoneNumber.Trim();
    }
}
