using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Sessions;

public record Session
{
    public string Token { get; init; }
    public User User { get; init; }
    public Guid UserId { get; init; }
    public DateTimeOffset Expiration { get; set; } = DateTimeOffset.UtcNow.AddHours(1);

    public Session(string token, User user)
    {
        Token = token;
        User = user;
        UserId = user.Id;
    }
}
