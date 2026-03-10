using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Application.Orders.Queries.GetOrdersByCustomerId;

namespace OrderManagement.API.Controllers;

/// <summary>
/// Orders REST endpoint.
/// Controllers are thin — no business logic, no direct repository access.
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Places a new order for an existing customer.
    /// </summary>
    [HttpPost("orders")]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderCommand command,
        CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetOrdersByCustomerId),
            new { customerId = command.CustomerId }, new { id });
    }

    /// <summary>
    /// Gets all orders for a given customer.
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    [HttpGet("customers/{customerId:int}/orders")]
    [ProducesResponseType(typeof(IReadOnlyList<OrderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrdersByCustomerId(
        int customerId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrdersByCustomerIdQuery(customerId), cancellationToken);
        return Ok(result);
    }
}
