using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Utility;

namespace SmartHome.BusinessLogic.Companies;

public class CompanyService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ISessionRepository _sessionRepository;

    public CompanyService(ICompanyRepository companyRepository, ISessionRepository sessionRepository)
    {
        _companyRepository = companyRepository;
        _sessionRepository = sessionRepository;
    }

    public PaginatedResult<CompanyListingDto> GetPaginatedCompanies(string token, int pageNumber, int pageSize,
        string? companyName = null,
        string? ownerFullName = null)
    {
        var loggedUser = _sessionRepository.GetSessionByToken(token).User;
        var hasPermission = loggedUser.Role.HasPermission(Permit.ViewAllCompanies);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to view companies");
        }

        var companies = _companyRepository.GetAllCompanies();
        var paginatedCompanies = companies
            .Where(c => companyName == null || c.Name!.Equals(companyName))
            .Where(c => ownerFullName == null || c.Owner.FullName.Equals(ownerFullName))
            .Select(c => new CompanyListingDto(c))
            .ToList();
        return new PaginatedResult<CompanyListingDto>
        {
            Records = paginatedCompanies, PageNumber = pageNumber, PageSize = pageSize, TotalRecords = paginatedCompanies.Count
        };
    }
}
