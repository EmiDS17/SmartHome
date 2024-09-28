namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class User
{
    public Guid Id { get; } = Guid.NewGuid();
    private string _firstName = null!;
    private string _lastName = null!;
    private string _email = null!;
    private string _password = null!;
    public Role Role { get; init; }
    public DateTimeOffset CreatedOn { get; } = DateTimeOffset.UtcNow;

    public User(string? firstName, string? lastName, string? email, string? password, Role role)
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
        set => _firstName = ValidFirstName(value);
    }

    public string? LastName
    {
        get => _lastName;
        set => _lastName = ValidLastName(value);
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

    private static string ValidFirstName(string? firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName?.Trim()))
        {
            throw new ArgumentNullException(nameof(firstName));
        }

        return firstName.Trim();
    }

    private static string ValidLastName(string? lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName?.Trim()))
        {
            throw new ArgumentNullException(nameof(lastName));
        }

        return lastName.Trim();
    }
}
