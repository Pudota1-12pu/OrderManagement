using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Customers.Commands.CreateCustomer;

/// <summary>
/// Handles CreateCustomerCommand.
/// Thin handler — delegates domain logic to the Customer aggregate.
/// Uses IUnitOfWork (never repositories directly) for persistence.
/// </summary>
public sealed class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateCustomerCommandHandler> _logger;

    public CreateCustomerCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateCustomerCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<int> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating customer with email {Email}", request.Email);

        var customer = new Customer(request.Name, request.Email);

        // Optionally set profile if address/phone were supplied
        if (!string.IsNullOrWhiteSpace(request.Address) && !string.IsNullOrWhiteSpace(request.PhoneNumber))
        {
            customer.SetProfile(request.Address, request.PhoneNumber);
        }

        await _unitOfWork.Customers.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Customer {CustomerId} created successfully", customer.Id);

        return customer.Id;
    }
}
