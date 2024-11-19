using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.DTOs;
using SmartHome.WebApi.Filters;

namespace SmartHome.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[ControllerExceptionFilter]
public class CompanyController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompanyController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpPost]
    public IActionResult CreateCompany([FromHeader(Name = "Authorization")] string token, [FromBody] CreateCompanyArgs company)
    {
        if (company == null)
        {
            return BadRequest("Company data is required.");
        }

        if (string.IsNullOrEmpty(token))
        {
            return BadRequest("Token is required.");
        }

        _companyService.CreateCompany(token, company);
        return Ok();
    }

    [HttpGet("paginated")]
    public IActionResult GetPaginatedCompanies([FromHeader(Name = "Authorization")] string token, [FromQuery] PaginatedCompaniesArgs args)
    {
        if (token.IsNullOrEmpty())
        {
            return Unauthorized();
        }

        var companies = _companyService.GetPaginatedCompanies(token, args);
        return Ok(companies);
    }

    [HttpGet("modelValidators")]
    public IActionResult GetModelValidators()
    {
        var modelValidators = _companyService.GetModelValidators();
        return Ok(modelValidators);
    }
}
