using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Users.DTOs;

public sealed record UserListingDto
{
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string FullName { get; init; }
    public string? Role { get; init; }
    public string CreatedOn { get; init; }

    public UserListingDto(User user)
    {
        FirstName = user.FirstName;
        LastName = user.LastName;
        FullName = $"{user.FirstName} {user.LastName}";
        Role = user.Role.ToString();
        CreatedOn = user.CreatedOn.ToString("yyyy-MM-dd");
    }
}
