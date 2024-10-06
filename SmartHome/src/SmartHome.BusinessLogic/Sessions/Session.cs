using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Sessions;

public record Session
{
    public string Token { get; init; } = Guid.NewGuid().ToString();
    public User User { get; init; }
    public DateTimeOffset Expiration { get; set; } = DateTimeOffset.UtcNow.AddHours(1);

    public Session(string token, User user)
    {
        Token = token;
        User = user;
    }
}
