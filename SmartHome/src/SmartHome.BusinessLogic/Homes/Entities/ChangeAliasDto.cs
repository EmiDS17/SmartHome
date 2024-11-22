namespace SmartHome.BusinessLogic.Homes.Entities;

public record ChangeAliasDto
{
    public string Alias { get; init; } = null!;

    public ChangeAliasDto(string alias)
    {
        Alias = alias;
    }
}
