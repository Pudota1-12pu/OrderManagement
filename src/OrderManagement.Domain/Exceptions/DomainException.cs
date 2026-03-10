namespace OrderManagement.Domain.Exceptions;

/// <summary>
/// Represents a violation of a domain rule.
/// Keeps domain logic errors distinct from infrastructure/application errors.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception inner) : base(message, inner) { }
}
