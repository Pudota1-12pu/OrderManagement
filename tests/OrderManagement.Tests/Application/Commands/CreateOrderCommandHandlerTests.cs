using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Infrastructure.Persistence;
using Xunit;

namespace OrderManagement.Tests.Application.Commands;

/// <summary>
/// Unit tests for CreateOrderCommandHandler.
/// Covers both happy path and business rule enforcement.
/// </summary>
public class CreateOrderCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly UnitOfWork _unitOfWork;
    private readonly CreateOrderCommandHandler _handler;

    public CreateOrderCommandHandlerTests()
    {
        _context = TestDbContextFactory.Create();
        _unitOfWork = new UnitOfWork(_context);
        _handler = new CreateOrderCommandHandler(_unitOfWork, NullLogger<CreateOrderCommandHandler>.Instance);
    }

    private async Task<Customer> SeedCustomerAsync()
    {
        var customer = new Customer("Test Customer", "test@example.com");
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsNewOrderId()
    {
        // Arrange
        var customer = await SeedCustomerAsync();
        var command = new CreateOrderCommand(customer.Id, DateTime.UtcNow, 99.99m);

        // Act
        var id = await _handler.Handle(command, CancellationToken.None);

        // Assert
        id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Handle_ValidCommand_PersistsOrderWithCorrectData()
    {
        // Arrange
        var customer = await SeedCustomerAsync();
        var orderDate = new DateTime(2024, 6, 15, 0, 0, 0, DateTimeKind.Utc);
        var command = new CreateOrderCommand(customer.Id, orderDate, 250.00m);

        // Act
        var id = await _handler.Handle(command, CancellationToken.None);

        // Assert
        var order = await _context.Orders.FindAsync(id);
        order.Should().NotBeNull();
        order!.CustomerId.Should().Be(customer.Id);
        order.TotalAmount.Should().Be(250.00m);
        order.Status.Should().Be("Pending");
    }

    [Fact]
    public async Task Handle_NonExistentCustomer_ThrowsDomainException()
    {
        // Arrange
        var command = new CreateOrderCommand(9999, DateTime.UtcNow, 100m);

        // Act & Assert
        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<DomainException>()
            .WithMessage("*9999*");
    }

    [Fact]
    public async Task Handle_MultipleOrders_AllLinkedToSameCustomer()
    {
        // Arrange
        var customer = await SeedCustomerAsync();

        // Act
        var id1 = await _handler.Handle(new CreateOrderCommand(customer.Id, DateTime.UtcNow, 10m), CancellationToken.None);
        var id2 = await _handler.Handle(new CreateOrderCommand(customer.Id, DateTime.UtcNow, 20m), CancellationToken.None);

        // Assert
        var orders = _context.Orders.Where(o => o.CustomerId == customer.Id).ToList();
        orders.Should().HaveCount(2);
        orders.Select(o => o.Id).Should().Contain(new[] { id1, id2 });
    }

    public void Dispose() => TestDbContextFactory.Destroy(_context);
}
