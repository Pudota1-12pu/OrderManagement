using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Customers.Commands.CreateCustomer;
using OrderManagement.Application.Customers.Queries.GetCustomerById;
using OrderManagement.Application.DTOs;

namespace OrderManagement.API.Controllers;

/// <summary>
/// Customers REST endpoint.
/// Thin controller — all logic delegated to MediatR handlers (SRP, DIP).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Creates a new customer (optionally with profile).
    /// </summary>
    /// <param name="command">Customer details</param>
    /// <returns>The ID of the newly created customer</returns>
    [HttpPost]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCustomer(
        [FromBody] CreateCustomerCommand command,
        CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetCustomerById), new { id }, new { id });
    }

    /// <summary>
    /// Gets a customer by ID, including their profile and all orders.
    /// </summary>
    /// <param name="id">Customer ID</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCustomerById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCustomerByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
