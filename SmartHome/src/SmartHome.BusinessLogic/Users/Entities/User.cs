using System.ComponentModel.DataAnnotations;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.DTOs;

namespace SmartHome.BusinessLogic.Users.Entities;

public record User()
{
    public Guid Id { get; } = Guid.NewGuid();
    private readonly string _firstName = null!;
    private readonly string _lastName = null!;
    private readonly string _email = null!;
    private readonly string _password = null!;

    public string FullName { get; private init; } = null!;

    public virtual Role Role { get; private init; } = null!;
    public Guid RoleId { get; private init; }

    private string? _photo;

    public virtual List<AssociatedHome> AssociatedHomes { get; init; } = [];

    public DateTimeOffset CreatedOn { get; } = DateTimeOffset.UtcNow.Date;

    public virtual Company? OwnedCompany { get; set; }
    public bool? IsIncomplete { get; set; }

    public User(string? firstName, string? lastName, string? email, string? password, Role role)
        : this()
    {
        FirstName = firstName;
        LastName = lastName;
        FullName = $"{FirstName} {LastName}";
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
        FullName = $"{FirstName} {LastName}";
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

    public string? Photo
    {
        get => _photo;
        set => _photo = value;
    }

    public virtual List<Notification> Notifications { get; } = [];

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
