namespace SmartHome.BusinessLogic.Companies.DTOs;

public record PaginatedCompaniesArgs
{
    public int PageNumber { get; }
    public int PageSize { get; }
    public string? CompanyName { get; }
    public string? OwnerFullName { get; }

    public PaginatedCompaniesArgs(int pageNumber, int pageSize, string? companyName = null,
        string? ownerFullName = null)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        CompanyName = companyName;
        OwnerFullName = ownerFullName;
    }
}
