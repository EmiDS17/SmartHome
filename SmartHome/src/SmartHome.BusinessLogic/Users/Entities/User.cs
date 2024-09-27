namespace SmartHome.BusinessLogic.Users.Entities;

public sealed class User
{
    public Guid Id { get; } = Guid.NewGuid();
    private string _firstName;
    private string _lastName;
    private string _email;
    private string _password;
    public Role Role { get; init; }
    public DateTimeOffset CreatedOn { get; } = DateTimeOffset.UtcNow;

    public User(string firstName, string lastName, string email, string password, Role role)
    {
        _firstName = firstName;
        _lastName = lastName;
        _email = email;
        _password = password;
        Role = role;
    }
}
