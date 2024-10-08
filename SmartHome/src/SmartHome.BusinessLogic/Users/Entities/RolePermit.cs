namespace SmartHome.BusinessLogic.Users.Entities;

public record RolePermit
{
    public Guid RoleId { get; init; }
    public virtual Role Role { get; init; } = null!;

    public Guid PermitId { get; init; }
    public virtual Permit Permit { get; init; } = null!;
}
