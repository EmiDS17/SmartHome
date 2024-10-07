using Microsoft.AspNetCore.Mvc;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.DTOs;

namespace SmartHome.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompanyController : ControllerBase
{
    private readonly CompanyService _companyService;

    public CompanyController(CompanyService companyService)
    {
        _companyService = companyService;
    }

    // POST: api/company
    [HttpPost]
    public IActionResult CreateCompany([FromHeader] string token, [FromBody] CreateCompanyArgs company)
    {
        return null;
    }

    // GET: api/company/{id}
    [HttpGet("{id}")]
    public IActionResult GetCompany(Guid id)
    {
        return null;
    }

    // GET: api/company
    [HttpGet]
    public IActionResult GetAllCompanies()
    {
        return null;
    }
}
