using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Sessions;

public record Session()
{
    public string Token { get; init; } = string.Empty;
    public User User { get; init; } = new();
    public Guid UserId { get; init; } = Guid.Empty;

    public Session(string token, User user)
        : this()
    {
        Token = token;
        User = user;
        UserId = user.Id;
    }
}
