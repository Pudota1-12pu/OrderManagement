using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Customers.Queries.GetCustomerById;

/// <summary>
/// Query: read-side of CQRS — returns a DTO, never modifies state.
/// </summary>
public record GetCustomerByIdQuery(int CustomerId) : IRequest<CustomerDto?>;
