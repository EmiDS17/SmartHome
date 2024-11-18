namespace SmartHome.BusinessLogic.Users.DTOs;

public record PaginatedAccountsArgs()
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public string? Role { get; set; }
    public string? FullName { get; set; }

    public PaginatedAccountsArgs(int pageNumber = 1, int pageSize = 10, string? role = null, string? fullName = null)
        : this()
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        Role = role;
        FullName = fullName;
    }
}
