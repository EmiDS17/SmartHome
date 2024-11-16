namespace SmartHome.BusinessLogic.Sessions.DTOs;

public record LoginResponse
{
    public string Token { get; set; }
    public string? Role { get; set; }

    public LoginResponse(string token, string? role)
    {
        Token = token;
        Role = role;
    }
}
