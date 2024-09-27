namespace SmartHome.BusinessLogic;

public sealed record class Home
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string AdressStreet { get; init; } = null!;

    public int AdressNumber { get; init; }

    public string Latitude { get; init; } = null!;

    public int NumberOfResidents { get; init; }

    public List<User> Members { get; set; } = null!;
}
