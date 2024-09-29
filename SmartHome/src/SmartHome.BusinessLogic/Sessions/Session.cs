using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Sessions;

public class Session
{
    public string Token { get; set; }
    public User User { get; set; }
    public DateTimeOffset Expiration { get; set; } = DateTimeOffset.UtcNow.AddHours(1);

    public Session(string token, User user)
    {
        Token = token;
        User = user;
    }
}
