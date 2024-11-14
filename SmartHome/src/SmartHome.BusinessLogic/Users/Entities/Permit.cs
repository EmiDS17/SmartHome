namespace SmartHome.BusinessLogic.Users.Entities;

public record Permit()
{
    #region seeded permits

    // Admin permits
    public static readonly Guid CreateAdmin = Guid.Parse("67e2bf41-d441-4e3b-a792-16fb83222cb6");
    public static readonly Guid DeleteAdmin = Guid.Parse("b5da279c-edcf-4cc7-971f-4e957fa88e4f");
    public static readonly Guid CreateCompanyOwner = Guid.Parse("e6cc0816-f1db-4840-80bc-9fd861813084");
    public static readonly Guid ViewAllAccounts = Guid.Parse("898f5dab-c255-46ef-8779-765e87e3b409");
    public static readonly Guid ViewAllCompanies = Guid.Parse("a115b085-47dd-417c-b622-ac65cf852348");

    // CompanyOwner permits
    public static readonly Guid CreateCompany = Guid.Parse("b08e0347-1085-4e10-a4a6-c5c2618dc0ce");
    public static readonly Guid CreateCamera = Guid.Parse("bed646c9-53d9-4141-84a5-046edb70c11c");
    public static readonly Guid CreateWindowSensor = Guid.Parse("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b");
    public static readonly Guid CreateMovementSensor = Guid.Parse("6701dcd6-e077-4c77-bf52-dbbaf5e24e64");
    public static readonly Guid CreateLamp = Guid.Parse("05c4f922-2d8a-40e6-8931-4b6ea0ea7021");

    // HomeOwner permits
    public static readonly Guid CreateHome = Guid.Parse("9e02de83-de1b-436f-821c-b85f666bb519");
    public static readonly Guid ManageMembers = Guid.Parse("a701ee33-558c-449d-b284-fde151084bb7");
    public static readonly Guid ManageDevices = Guid.Parse("474ea71e-0be6-4d1d-85c7-6439345ef41c");
    public static readonly Guid ConfigureNotifications = Guid.Parse("d8e931a7-8784-440e-a32f-d49ea8303f28");

    #endregion

    public string Name { get; init; } = null!;
    public Guid Id { get; init; } = Guid.NewGuid();

    public Permit(string name)
        : this()
    {
        Name = name;
    }

    public override string ToString()
    {
        return Name;
    }
}
