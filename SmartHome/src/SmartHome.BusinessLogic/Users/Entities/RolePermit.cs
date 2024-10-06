namespace SmartHome.BusinessLogic.Users.Entities;

public record RolePermit
{
    public Guid RoleId { get; init; }
    public Role Role { get; init; } = null!;

    public Guid PermitId { get; init; }
    public Permit Permit { get; init; } = null!;
}
