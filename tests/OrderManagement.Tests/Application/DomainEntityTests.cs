using FluentAssertions;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Exceptions;
using Xunit;

namespace OrderManagement.Tests.Application;

/// <summary>
/// Tests for domain entity rules — pure unit tests, no infrastructure.
/// </summary>
public class DomainEntityTests
{
    [Fact]
    public void Customer_PlaceOrder_ValidData_AddsOrderToCollection()
    {
        var customer = new Customer("John Doe", "john@example.com");
        var order = customer.PlaceOrder(DateTime.UtcNow, 100m);

        customer.Orders.Should().HaveCount(1);
        order.TotalAmount.Should().Be(100m);
        order.Status.Should().Be("Pending");
    }

    [Fact]
    public void Customer_PlaceOrder_ZeroTotal_ThrowsDomainException()
    {
        var customer = new Customer("Jane Doe", "jane@example.com");

        var act = () => customer.PlaceOrder(DateTime.UtcNow, 0m);

        act.Should().Throw<DomainException>().WithMessage("*greater than zero*");
    }

    [Fact]
    public void Customer_PlaceOrder_NegativeTotal_ThrowsDomainException()
    {
        var customer = new Customer("Sam Doe", "sam@example.com");

        var act = () => customer.PlaceOrder(DateTime.UtcNow, -10m);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Customer_SetProfile_SetsAddressAndPhone()
    {
        var customer = new Customer("Lily Doe", "lily@example.com");
        customer.SetProfile("789 Pine Rd", "+1-555-0199");

        customer.Profile.Should().NotBeNull();
        customer.Profile!.Address.Should().Be("789 Pine Rd");
        customer.Profile.PhoneNumber.Should().Be("+1-555-0199");
    }

    [Fact]
    public void Customer_EmptyName_ThrowsDomainException()
    {
        var act = () => new Customer("", "valid@example.com");

        act.Should().Throw<DomainException>().WithMessage("*name*");
    }

    [Fact]
    public void Customer_CanPlaceMultipleOrders()
    {
        var customer = new Customer("Multi Order", "multi@example.com");

        customer.PlaceOrder(DateTime.UtcNow, 10m);
        customer.PlaceOrder(DateTime.UtcNow, 20m);
        customer.PlaceOrder(DateTime.UtcNow, 30m);

        customer.Orders.Should().HaveCount(3);
    }

    [Fact]
    public void FluentValidation_CreateCustomerCommand_EmptyName_Fails()
    {
        var validator = new OrderManagement.Application.Customers.Commands.CreateCustomer.CreateCustomerCommandValidator();
        var command = new OrderManagement.Application.Customers.Commands.CreateCustomer.CreateCustomerCommand("", "valid@example.com", null, null);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void FluentValidation_CreateOrderCommand_ZeroTotal_Fails()
    {
        var validator = new OrderManagement.Application.Orders.Commands.CreateOrder.CreateOrderCommandValidator();
        var command = new OrderManagement.Application.Orders.Commands.CreateOrder.CreateOrderCommand(1, DateTime.UtcNow, 0m);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "TotalAmount");
    }
}
