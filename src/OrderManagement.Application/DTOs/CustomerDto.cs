namespace OrderManagement.Application.DTOs;

public record CustomerDto(
    int Id,
    string Name,
    string Email,
    DateTime CreatedAt,
    CustomerProfileDto? Profile,
    IReadOnlyList<OrderDto> Orders);

public record CustomerProfileDto(
    int Id,
    string Address,
    string PhoneNumber);

public record OrderDto(
    int Id,
    int CustomerId,
    DateTime OrderDate,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt);
