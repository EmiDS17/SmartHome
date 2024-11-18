namespace SmartHome.BusinessLogic.Companies.DTOs;

public record PaginatedCompaniesArgs()
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public string? CompanyName { get; set; }
    public string? OwnerFullName { get; set; }

    public PaginatedCompaniesArgs(int pageNumber = 1, int pageSize = 10, string? companyName = null,
        string? ownerFullName = null)
        : this()
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        CompanyName = companyName;
        OwnerFullName = ownerFullName;
    }
}
