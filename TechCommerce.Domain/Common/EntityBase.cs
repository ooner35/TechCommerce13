namespace TechCommerce.Domain.Common;

public abstract class EntityBase
{
    public Guid Id { get; set; } = Guid.CreateVersion7(TimeProvider.System.GetLocalNow());
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = TimeProvider.System.GetLocalNow();
    public DateTimeOffset? ModifiedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}
