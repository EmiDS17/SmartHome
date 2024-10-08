namespace SmartHome.BusinessLogic.Users.DTOs;

public record PaginatedAccountsArgs
{
    public int PageNumber { get; }
    public int PageSize { get; }
    public string? Role { get; }
    public string? FullName { get; }

    public PaginatedAccountsArgs(int pageNumber = 1, int pageSize = 10, string? role = null, string? fullName = null)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        Role = role;
        FullName = fullName;
    }
}
