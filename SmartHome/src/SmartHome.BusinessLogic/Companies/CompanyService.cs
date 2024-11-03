using System.Security.Authentication;
using ModeloValidador.Abstracciones;
using SmartHome.BusinessLogic.Companies.DTOs;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility;
using SmartHome.BusinessLogic.Utility.AssemblyLoaders;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.BusinessLogic.Companies;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAssemblyLoader<IModeloValidador> _assemblyLoader;

    public CompanyService(ICompanyRepository companyRepository, ISessionRepository sessionRepository,
        IUserRepository userRepository, IAssemblyLoader<IModeloValidador> assemblyLoader)
    {
        _companyRepository = companyRepository;
        _sessionRepository = sessionRepository;
        _userRepository = userRepository;
        _assemblyLoader = assemblyLoader;
    }

    public void CreateCompany(string token, CreateCompanyArgs args)
    {
        var loggedUser = GetUserFromSession(token);

        var hasPermission = loggedUser.Role.HasPermission(Permit.CreateCompany);
        if (!hasPermission)
        {
            throw new PermissionDeniedException("You do not have permission to create a company");
        }

        if (loggedUser.IsIncomplete is false)
        {
            throw new InvalidOperationException("You already own a company");
        }

        var modelValidator = _assemblyLoader.GetImplementation(args.ModelValidatorImplementationName);
        if (modelValidator is null)
        {
            throw new InvalidOperationException("Model validator not found");
        }

        var company = new Company(args.CompanyName, loggedUser, args.LogoPath, args.Rut, modelValidator);
        loggedUser.OwnedCompany = company;
        loggedUser.IsIncomplete = false;

        _companyRepository.AddCompany(company);
        _userRepository.UpdateUser(loggedUser);
    }

    public PaginatedResult<CompanyListingDto> GetPaginatedCompanies(string token, PaginatedCompaniesArgs args)
    {
        var companies = GetAllCompanies(token).AsQueryable();

        companies = FilterByCompanyName(args.CompanyName, companies);

        companies = FilterByCompanyOwner(args.OwnerFullName, companies);

        var totalRecords = companies.Count();

        var totalPages = (int)Math.Ceiling((double)totalRecords / args.PageSize);

        var paginatedCompanies = companies
            .Skip((args.PageNumber - 1) * args.PageSize)
            .Take(args.PageSize)
            .Select(c => new CompanyListingDto(c))
            .ToList();

        return new PaginatedResult<CompanyListingDto>
        {
            Records = paginatedCompanies,
            PageNumber = args.PageNumber,
            PageSize = args.PageSize,
            TotalRecords = paginatedCompanies.Count,
            TotalPages = totalPages
        };
    }

    public List<string> GetModelValidators()
    {
        var modelValidators = _assemblyLoader.GetImplementations();
        if (modelValidators.Count == 0)
        {
            throw new InvalidOperationException("There are no model validators available");
        }

        return modelValidators;
    }

    #region auxiliary methods

    private User GetUserFromSession(string token)
    {
        var session = _sessionRepository.GetSessionByToken(token);
        if (session is null)
        {
            throw new AuthenticationException("Invalid session or token.");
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
            throw new PermissionDeniedException("You do not have permission to view all companies");
        }

        return _companyRepository.GetAllCompanies();
    }

    private static IQueryable<Company> FilterByCompanyOwner(string? ownerFullName, IQueryable<Company> companies)
    {
        if (!string.IsNullOrEmpty(ownerFullName))
        {
            companies = companies
                .Where(c => c.Owner.FullName.Contains(ownerFullName, StringComparison.OrdinalIgnoreCase));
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
