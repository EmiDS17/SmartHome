namespace SmartHome.BusinessLogic.Homes.Entities;

public record HomePermitAssociation()
{
    public Guid UserId { get; init; }
    public Guid HomeId { get; init; }

    public virtual AssociatedHome AssociatedHome { get; init; } = null!;

    public Guid HomePermitId { get; init; }
    public virtual HomePermit Permit { get; init; } = null!;

    public HomePermitAssociation(Guid userId, Guid homeId, Guid homePermitId)
        : this()
    {
        UserId = userId;
        HomeId = homeId;
        HomePermitId = homePermitId;
    }
}
