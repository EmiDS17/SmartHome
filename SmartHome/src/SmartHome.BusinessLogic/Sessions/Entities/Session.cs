using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Sessions.Entities;

public record Session()
{
    public string Token { get; init; } = string.Empty;
    public virtual User User { get; init; } = null!;
    public Guid UserId { get; init; } = Guid.Empty;

    public Session(string token, User user)
        : this()
    {
        Token = token;
        User = user;
        UserId = user.Id;
    }
}
