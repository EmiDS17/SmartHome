using SmartHome.BusinessLogic.Companies.DTOs;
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

        var hasPermission = loggedUser.Role.HasPermission(Permit.CreateCompany);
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

    public PaginatedResult<CompanyListingDto> GetPaginatedCompanies(string token, int pageNumber, int pageSize,
        string? companyName = null,
        string? ownerFullName = null)
    {
        var companies = GetAllCompanies(token).AsQueryable();

        companies = FilterByCompanyName(companyName, companies);

        companies = FilterByCompanyOwner(ownerFullName, companies);

        var totalRecords = companies.Count();

        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

        var paginatedCompanies = companies
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CompanyListingDto(c))
            .ToList();

        return new PaginatedResult<CompanyListingDto>
        {
            Records = paginatedCompanies,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = paginatedCompanies.Count,
            TotalPages = totalPages
        };
    }

    #region auxiliary methods

    private User GetUserFromSession(string token)
    {
        var session = _sessionRepository.GetSessionByToken(token);
        if (session is null)
        {
            throw new UnauthorizedAccessException("Invalid session or token.");
        }

        return session.User;
    }

    private bool UserHasPermission(string token, Guid permitId)
    {
        var loggedUser = GetUserFromSession(token);
        return loggedUser.Role.HasPermission(permitId);
    }

    private List<Company> GetAllCompanies(string token)
    {
        var hasPermission = UserHasPermission(token, Permit.ViewAllCompanies);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to view all companies");
        }

        return _companyRepository.GetAllCompanies();
    }

    private static IQueryable<Company> FilterByCompanyOwner(string? ownerFullName, IQueryable<Company> companies)
    {
        if (!string.IsNullOrEmpty(ownerFullName))
        {
            companies = companies
                .Where(c => c.Owner != null &&
                            c.Owner.FullName.Contains(ownerFullName, StringComparison.OrdinalIgnoreCase));
        }

        return companies;
    }

    private static IQueryable<Company> FilterByCompanyName(string? companyName, IQueryable<Company> companies)
    {
        if (!string.IsNullOrEmpty(companyName))
        {
            companies = companies
                .Where(c => c.Name != null && c.Name.Contains(companyName, StringComparison.OrdinalIgnoreCase));
        }

        return companies;
    }
    #endregion
}
