using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TaskTracker.Domain.Common;

namespace TaskTracker.Infrastructure.Persistence;

/// <summary>
/// Stamps CreatedAt/UpdatedAt on <see cref="IAuditable"/> entities at save time.
/// Domain has no clock dependency; this is the only place wall-clock time enters writes.
/// </summary>
public sealed class AuditableEntitySaveChangesInterceptor(TimeProvider timeProvider)
    : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
            Stamp(eventData.Context);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
            Stamp(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    private void Stamp(DbContext ctx)
    {
        var now = timeProvider.GetUtcNow();
        foreach (EntityEntry entry in ctx.ChangeTracker.Entries())
        {
            if (entry.Entity is not IAuditable auditable) continue;

            switch (entry.State)
            {
                case EntityState.Added:
                    auditable.SetCreatedAt(now);
                    auditable.SetUpdatedAt(now);
                    break;
                case EntityState.Modified:
                    auditable.SetUpdatedAt(now);
                    break;
            }
        }
    }
}
