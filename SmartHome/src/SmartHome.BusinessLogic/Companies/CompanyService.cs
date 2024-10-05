using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility;

namespace SmartHome.BusinessLogic.Companies;

public class CompanyService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IUserRepository _userRepository;

    public CompanyService(ICompanyRepository companyRepository, ISessionRepository sessionRepository,
        IUserRepository userRepository)
    {
        _companyRepository = companyRepository;
        _sessionRepository = sessionRepository;
        _userRepository = userRepository;
    }

    public void CreateCompany(string token, string name, string logoPath, int rut)
    {
        var loggedUser = GetUserFromSession(token);

        var hasPermission = loggedUser.Role!.HasPermission(Permit.CreateCompany);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to create a company");
        }

        if (loggedUser.IsIncomplete is false)
        {
            throw new InvalidOperationException("You already own a company");
        }

        var company = new Company(name, loggedUser, logoPath, rut);
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _companyRepository.AddCompany(company);
        _userRepository.UpdateUser(loggedUser);
    }

    private User GetUserFromSession(string token)
    {
        var session = _sessionRepository.GetSessionByToken(token);
        if (session is null)
        {
            throw new UnauthorizedAccessException("Invalid session or token.");
        }

        return session.User;
    }

    public PaginatedResult<CompanyListingDto> GetPaginatedCompanies(string token, int pageNumber, int pageSize,
        string? companyName = null,
        string? ownerFullName = null)
    {
        var companies = GetAllCompanies(token);
        var paginatedCompanies = companies
            .Where(c => companyName == null || c.Name!.Equals(companyName))
            .Where(c => ownerFullName == null || c.Owner.FullName.Equals(ownerFullName))
            .Select(c => new CompanyListingDto(c))
            .ToList();

        return new PaginatedResult<CompanyListingDto>
        {
            Records = paginatedCompanies,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = paginatedCompanies.Count
        };
    }

    #region auxiliary methods

    private bool LoggedUserHasPermission(string token, Permit permit)
    {
        var loggedUser = _sessionRepository.GetSessionByToken(token).User;
        return loggedUser.Role.HasPermission(permit);
    }

    private List<Company> GetAllCompanies(string token)
    {
        var hasPermission = LoggedUserHasPermission(token, Permit.ViewAllCompanies);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to view all companies");
        }

        return _companyRepository.GetAllCompanies();
    }

    #endregion
}
