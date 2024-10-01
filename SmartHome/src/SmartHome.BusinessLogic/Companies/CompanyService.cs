using SmartHome.BusinessLogic.Utility;

namespace SmartHome.BusinessLogic.Companies;

public class CompanyService
{
    private readonly ICompanyRepository _companyRepository;

    public CompanyService(ICompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    public PaginatedResult<CompanyListingDto> GetPaginatedCompanies(string token, int pageNumber, int pageSize, string? companyName = null,
        string? ownerFullName = null)
    {
        var accounts = _companyRepository.GetAllCompanies();
        return new PaginatedResult<CompanyListingDto>
        {
            Records = [],
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = accounts.Count
        };
    }
}
