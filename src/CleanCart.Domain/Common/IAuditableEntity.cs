namespace CleanCart.Domain.Common;

/// <summary>
/// Marks an entity as auditable, tracking creation and modification timestamps.
/// </summary>
public interface IAuditableEntity
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
}
