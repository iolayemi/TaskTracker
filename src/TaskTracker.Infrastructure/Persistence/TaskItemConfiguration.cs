using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.Infrastructure.Persistence;

internal sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    /// <summary>
    /// SQLite cannot ORDER BY / WHERE a DateTimeOffset column. We store as
    /// long ticks (UTC) so queries translate. Read side reconstructs as
    /// DateTimeOffset in UTC, which is fine because the domain only ever
    /// sets UtcNow via the audit interceptor.
    /// </summary>
    private static readonly ValueConverter<DateTimeOffset, long> DtoToTicks =
        new(v => v.UtcTicks, v => new DateTimeOffset(v, TimeSpan.Zero));

    private static readonly ValueConverter<DateTimeOffset?, long?> NullableDtoToTicks =
        new(v => v.HasValue ? v.Value.UtcTicks : null,
            v => v.HasValue ? new DateTimeOffset(v.Value, TimeSpan.Zero) : null);

    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("Tasks");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(TaskItem.TitleMaxLength);

        builder.Property(t => t.Description)
            .HasMaxLength(2000);

        builder.Property(t => t.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasConversion<string>();

        builder.Property(t => t.DueDate).HasConversion(NullableDtoToTicks);
        builder.Property(t => t.CreatedAt).HasConversion(DtoToTicks).IsRequired();
        builder.Property(t => t.UpdatedAt).HasConversion(DtoToTicks).IsRequired();

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Tasks_Status",
            $"Status IN ('{TaskItemStatus.Todo}', '{TaskItemStatus.InProgress}', '{TaskItemStatus.Done}')"));

        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.DueDate);
    }
}
