namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class User
{
    public Guid Id { get; } = Guid.NewGuid();
    private string? _firstName;
    private string? _lastName;
    private string? _email;
    private string? _password;
    public Role Role { get; init; }
    public DateTimeOffset CreatedOn { get; } = DateTimeOffset.UtcNow;

    public User(string? firstName, string lastName, string email, string password, Role role)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Password = password;
        Role = role;
    }

    public string? FirstName
    {
        get => _firstName;
        set => _firstName = ValidName(value);
    }

    public string? LastName
    {
        get => _lastName;
        set => _lastName = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string? Email
    {
        get => _email;
        set => _email = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string? Password
    {
        get => _password;
        set => _password = value ?? throw new ArgumentNullException(nameof(value));
    }

    private string ValidName(string? firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentNullException(nameof(firstName));
        }

        return firstName;
    }
}
