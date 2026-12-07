namespace FeeLedger.Api.Shared.Domain;

/// <summary>Base class of every table row.</summary>
public abstract class Entity
{
    /// <summary>A version 7 GUID: it starts with the creation time, which keeps the primary key index compact.</summary>
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    /// <summary>Set automatically when a changed entity is saved.</summary>
    public DateTimeOffset? UpdatedAt { get; private set; }

    public void MarkUpdated() => UpdatedAt = DateTimeOffset.UtcNow;
}
