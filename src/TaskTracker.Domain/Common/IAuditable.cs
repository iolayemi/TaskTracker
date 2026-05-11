namespace TaskTracker.Domain.Common;

/// <summary>
/// Marker for entities whose CreatedAt / UpdatedAt timestamps are
/// stamped by the persistence layer via a SaveChangesInterceptor.
/// Keeps the domain free of any IClock dependency.
/// </summary>
public interface IAuditable
{
    DateTimeOffset CreatedAt { get; }
    DateTimeOffset UpdatedAt { get; }

    void SetCreatedAt(DateTimeOffset timestamp);
    void SetUpdatedAt(DateTimeOffset timestamp);
}
