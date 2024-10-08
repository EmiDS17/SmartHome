using Microsoft.AspNetCore.Mvc;
using SmartHome.BusinessLogic.Homes;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.WebApi.Filters;

namespace SmartHome.WebApi.Controllers;

[ServiceFilter(typeof(ControllerExceptionFilter))]
[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    private readonly HomeService _homeService;

    public HomeController(HomeService homeService)
    {
        _homeService = homeService;
    }

    [HttpPost("create")]
    public IActionResult Create([FromHeader] string token, [FromBody] CreateHomeArgs homeArgs)
    {
        if (homeArgs == null)
        {
            return BadRequest("Home data is required.");
        }

        if (string.IsNullOrEmpty(token))
        {
            return BadRequest("Token is required.");
        }

        var result = _homeService.Create(homeArgs, token);
        return Ok(result);
    }

    [HttpPost("{homeGuid}/members/{userGuid}")]
    public IActionResult AddMember(string homeGuid, [FromHeader] string token, string userGuid, [FromBody] bool notifications, [FromBody] bool addDevices, [FromBody] bool listDevices)
    {
        if (string.IsNullOrEmpty(homeGuid))
        {
            return BadRequest("Home GUID is required.");
        }

        if (string.IsNullOrEmpty(token))
        {
            return BadRequest("Token is required.");
        }

        _homeService.AddMember(homeGuid, token, userGuid, notifications, addDevices, listDevices);
        return Ok();
    }

    [HttpGet("{id}")]
    public IActionResult GetById(string id)
    {
        var result = _homeService.GetById(id);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteById(string id)
    {
        _homeService.DeleteById(id);
        return Ok();
    }

    [HttpPost("{homeGuid}/devices/{deviceGuid}")]
    public IActionResult AddDevice(string homeGuid, string deviceGuid, [FromHeader] string token)
    {
        _homeService.AddDevice(homeGuid, deviceGuid, token);
        return Ok();
    }

    [HttpGet("{homeGuid}/members")]
    public IActionResult GetMembers(string homeGuid, [FromHeader] string token)
    {
        var members = _homeService.GetMembers(homeGuid, token);
        return Ok(members);
    }

    [HttpGet("{homeGuid}/devices")]
    public IActionResult GetDevices(string homeGuid, [FromHeader] string token)
    {
        var devices = _homeService.GetDevices(homeGuid, token);
        return Ok(devices);
    }

    [HttpPost("{homeGuid}/notifications")]
    public IActionResult ReceivesNotifications(string homeGuid, [FromHeader] string token, [FromBody] string userGuid)
    {
        _homeService.ReceivesNotifications(homeGuid, token, userGuid);
        return Ok();
    }
}
