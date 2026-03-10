namespace OrderManagement.Domain.Entities;

/// <summary>
/// Base class for all domain entities.
/// Provides a strongly-typed Id and equality based on identity (DDD Entity pattern).
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; protected set; }

    protected BaseEntity() { }
    protected BaseEntity(int id) => Id = id;

    public override bool Equals(object? obj)
    {
        if (obj is not BaseEntity other) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;
        return Id == other.Id;
    }

    public override int GetHashCode() => Id.GetHashCode();
}
