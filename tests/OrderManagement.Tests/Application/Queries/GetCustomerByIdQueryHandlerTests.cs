using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using OrderManagement.Application.Customers.Queries.GetCustomerById;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Persistence;
using Xunit;

namespace OrderManagement.Tests.Application.Queries;

/// <summary>
/// Unit tests for GetCustomerByIdQueryHandler.
/// Verifies read-side returns correct DTOs including profile and orders.
/// </summary>
public class GetCustomerByIdQueryHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly UnitOfWork _unitOfWork;
    private readonly GetCustomerByIdQueryHandler _handler;

    public GetCustomerByIdQueryHandlerTests()
    {
        _context = TestDbContextFactory.Create();
        _unitOfWork = new UnitOfWork(_context);
        _handler = new GetCustomerByIdQueryHandler(_unitOfWork, NullLogger<GetCustomerByIdQueryHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ExistingCustomer_ReturnsCorrectDto()
    {
        // Arrange
        var customer = new Customer("Eve Taylor", "eve@example.com");
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Act
        var dto = await _handler.Handle(new GetCustomerByIdQuery(customer.Id), CancellationToken.None);

        // Assert
        dto.Should().NotBeNull();
        dto!.Name.Should().Be("Eve Taylor");
        dto.Email.Should().Be("eve@example.com");
    }

    [Fact]
    public async Task Handle_CustomerWithProfileAndOrders_MapsAllData()
    {
        // Arrange
        var customer = new Customer("Frank Green", "frank@example.com");
        customer.SetProfile("456 Oak Ave", "+44-20-0000-0000");
        customer.PlaceOrder(DateTime.UtcNow, 150.00m);
        customer.PlaceOrder(DateTime.UtcNow, 75.50m);
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Act
        var dto = await _handler.Handle(new GetCustomerByIdQuery(customer.Id), CancellationToken.None);

        // Assert
        dto.Should().NotBeNull();
        dto!.Profile.Should().NotBeNull();
        dto.Profile!.Address.Should().Be("456 Oak Ave");
        dto.Orders.Should().HaveCount(2);
        dto.Orders.Sum(o => o.TotalAmount).Should().Be(225.50m);
    }

    [Fact]
    public async Task Handle_NonExistentCustomer_ReturnsNull()
    {
        // Act
        var dto = await _handler.Handle(new GetCustomerByIdQuery(99999), CancellationToken.None);

        // Assert
        dto.Should().BeNull();
    }

    [Fact]
    public async Task Handle_CustomerWithNoProfile_ReturnsNullProfile()
    {
        // Arrange
        var customer = new Customer("Grace Hill", "grace@example.com");
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Act
        var dto = await _handler.Handle(new GetCustomerByIdQuery(customer.Id), CancellationToken.None);

        // Assert
        dto!.Profile.Should().BeNull();
        dto.Orders.Should().BeEmpty();
    }

    public void Dispose() => TestDbContextFactory.Destroy(_context);
}
