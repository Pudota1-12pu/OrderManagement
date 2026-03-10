using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using OrderManagement.Application.Customers.Commands.CreateCustomer;
using OrderManagement.Application.Customers.Queries.GetCustomerById;
using OrderManagement.Infrastructure.Persistence;
using Xunit;

namespace OrderManagement.Tests.Application.Commands;

/// <summary>
/// Unit tests for CreateCustomerCommandHandler.
/// Uses in-memory database — no mocks required for repository/UoW as they are thin wrappers.
/// Follows TDD-style: tests specify expected behaviour first.
/// </summary>
public class CreateCustomerCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly UnitOfWork _unitOfWork;
    private readonly CreateCustomerCommandHandler _handler;

    public CreateCustomerCommandHandlerTests()
    {
        _context = TestDbContextFactory.Create();
        _unitOfWork = new UnitOfWork(_context);
        _handler = new CreateCustomerCommandHandler(_unitOfWork, NullLogger<CreateCustomerCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsNewCustomerId()
    {
        // Arrange
        var command = new CreateCustomerCommand("Alice Smith", "alice@example.com", null, null);

        // Act
        var id = await _handler.Handle(command, CancellationToken.None);

        // Assert
        id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Handle_ValidCommand_PersistsCustomerToDatabase()
    {
        // Arrange
        var command = new CreateCustomerCommand("Bob Jones", "bob@example.com", null, null);

        // Act
        var id = await _handler.Handle(command, CancellationToken.None);

        // Assert
        var customer = await _context.Customers.FindAsync(id);
        customer.Should().NotBeNull();
        customer!.Name.Should().Be("Bob Jones");
        customer.Email.Should().Be("bob@example.com");
    }

    [Fact]
    public async Task Handle_WithProfile_PersistsProfileToDatabase()
    {
        // Arrange
        var command = new CreateCustomerCommand(
            "Carol White", "carol@example.com",
            "123 Main St", "+1-800-555-0100");

        // Act
        var id = await _handler.Handle(command, CancellationToken.None);

        // Assert
        var customer = await _context.Customers.FindAsync(id);
        customer.Should().NotBeNull();

        var profile = _context.CustomerProfiles.FirstOrDefault(p => p.CustomerId == id);
        profile.Should().NotBeNull();
        profile!.Address.Should().Be("123 Main St");
        profile.PhoneNumber.Should().Be("+1-800-555-0100");
    }

    [Fact]
    public async Task Handle_CreatesCustomer_WithCorrectTimestamp()
    {
        // Arrange
        var before = DateTime.UtcNow.AddSeconds(-1);
        var command = new CreateCustomerCommand("Dave Brown", "dave@example.com", null, null);

        // Act
        var id = await _handler.Handle(command, CancellationToken.None);

        // Assert
        var customer = await _context.Customers.FindAsync(id);
        customer!.CreatedAt.Should().BeAfter(before).And.BeBefore(DateTime.UtcNow.AddSeconds(1));
    }

    public void Dispose() => TestDbContextFactory.Destroy(_context);
}
