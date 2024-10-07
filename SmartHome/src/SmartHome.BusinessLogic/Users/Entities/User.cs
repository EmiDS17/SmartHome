using System.ComponentModel.DataAnnotations;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.DTOs;

namespace SmartHome.BusinessLogic.Users.Entities;

public sealed record User()
{
    public Guid Id { get; } = Guid.NewGuid();
    private readonly string _firstName = null!;
    private readonly string _lastName = null!;
    private readonly string _email = null!;
    private readonly string _password = null!;

    public Role Role { get; private init; } = null!;
    public Guid RoleId { get; private init; }

    private string _photo = null!;

    private List<AssociatedHome> _associatedHomes = [];

    public DateTimeOffset CreatedOn { get; } = DateTimeOffset.UtcNow;
    public Company? OwnedCompany { get; set; }
    public bool? IsIncomplete = null;

    public User(string? firstName, string? lastName, string? email, string? password, Role role)
        : this()
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Password = password;
        Role = role;
        RoleId = role.Id;
    }

    public User(CreateUserArgs userArgs, Role role)
        : this()
    {
        FirstName = userArgs.FirstName;
        LastName = userArgs.LastName;
        Email = userArgs.Email;
        Password = userArgs.Password;
        Role = role;
        RoleId = role.Id;
    }

    [MaxLength(50)]
    public string? FirstName
    {
        get => _firstName;
        init => _firstName = ValidFirstName(value);
    }

    [MaxLength(50)]
    public string? LastName
    {
        get => _lastName;
        init => _lastName = ValidLastName(value);
    }

    public string FullName => $"{FirstName} {LastName}";

    [MaxLength(50)]
    public string? Email
    {
        get => _email;
        init => _email = ValidEmail(value);
    }

    [MaxLength(50)]
    public string? Password
    {
        get => _password;
        init => _password = ValidPassword(value);
    }

    public string Photo
    {
        get => _photo;
        set => _photo = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<AssociatedHome> AssociatedHomes
    {
        get => _associatedHomes;
        set => _associatedHomes = value ?? throw new ArgumentNullException(nameof(value));
    }

    #region Auxiliary Validation Methods

    private static string ValidFirstName(string? firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName?.Trim()))
        {
            throw new ArgumentNullException(nameof(firstName), "First name cannot be null or empty");
        }

        if (firstName.Trim().Length > 50)
        {
            throw new ArgumentException("First name cannot be longer than 50 characters", nameof(firstName));
        }

        return firstName.Trim();
    }

    private static string ValidLastName(string? lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName?.Trim()))
        {
            throw new ArgumentNullException(nameof(lastName), "Last name cannot be null or empty");
        }

        if (lastName.Trim().Length > 50)
        {
            throw new ArgumentException("Last name cannot be longer than 50 characters", nameof(lastName));
        }

        return lastName.Trim();
    }

    private static string ValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email?.Trim()))
        {
            throw new ArgumentNullException(nameof(email), "Email cannot be null or empty");
        }

        if (!new EmailAddressAttribute().IsValid(email))
        {
            throw new ArgumentException("The email is not valid");
        }

        if (email.Trim().Length > 50)
        {
            throw new ArgumentException("Email cannot be longer than 50 characters", nameof(email));
        }

        return email.Trim();
    }

    private static string ValidPassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password?.Trim()))
        {
            throw new ArgumentNullException(nameof(password), "Password cannot be null or empty");
        }

        if (password.Trim().Length > 50)
        {
            throw new ArgumentException("Password cannot be longer than 50 characters", nameof(password));
        }

        return password.Trim();
    }

    #endregion
}
