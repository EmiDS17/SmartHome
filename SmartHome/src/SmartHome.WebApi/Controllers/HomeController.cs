using Microsoft.AspNetCore.Mvc;
using SmartHome.BusinessLogic.Homes.DTOs;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Homes.Services;
using SmartHome.WebApi.Filters;

namespace SmartHome.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[ControllerExceptionFilter]
public class HomeController : ControllerBase
{
    private readonly IHomeService _homeService;

    public HomeController(IHomeService homeService)
    {
        _homeService = homeService;
    }

    [HttpPost("create")]
    public IActionResult Create([FromHeader(Name = "Authorization")] string token, [FromBody] CreateHomeArgs homeArgs)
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
    public IActionResult AddMember(string homeGuid, [FromHeader(Name = "Authorization")] string token, string userGuid,
        [FromBody] AddMemberArgs args)
    {
        if (string.IsNullOrEmpty(homeGuid))
        {
            return BadRequest("Home GUID is required.");
        }

        if (string.IsNullOrEmpty(token))
        {
            return BadRequest("Token is required.");
        }

        _homeService.AddMember(homeGuid, userGuid, token, args.Notifications, args.AddDevices, args.ListDevices);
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

    [HttpPost("{homeGuid}/device/{deviceGuid}")]
    public IActionResult AddDevice(string homeGuid, string deviceGuid,
        [FromHeader(Name = "Authorization")] string token, string alias = "")
    {
        _homeService.AddDevice(homeGuid, deviceGuid, token, alias);
        return Ok();
    }

    [HttpGet("{homeGuid}/members")]
    public IActionResult GetMembers(string homeGuid, [FromHeader(Name = "Authorization")] string token)
    {
        var members = _homeService.GetMembers(homeGuid, token);
        return Ok(members);
    }

    [HttpGet("{homeGuid}/devices")]
    public IActionResult GetDevices(string homeGuid, [FromHeader(Name = "Authorization")] string token)
    {
        var devices = _homeService.GetDevices(homeGuid, token, string.Empty);
        return Ok(devices);
    }

    [HttpGet("{homeGuid}/rooms/{roomName}/devices")]
    public IActionResult GetDevices(string homeGuid, [FromHeader(Name = "Authorization")] string token, string roomName)
    {
        var devices = _homeService.GetDevices(homeGuid, token, roomName);
        return Ok(devices);
    }

    [HttpPost("{homeGuid}/notifications/{userGuid}")]
    public IActionResult ReceivesNotifications(string homeGuid, [FromHeader(Name = "Authorization")] string token,
        string userGuid)
    {
        _homeService.ReceivesNotifications(homeGuid, token, userGuid);
        return Ok();
    }

    [HttpPost("homeDevices/{hardwareId}/changeAlias")]
    public IActionResult ChangeAlias([FromHeader(Name = "Authorization")] string token, string hardwareId,
        [FromBody] ChangeAliasDto alias)
    {
        _homeService.ChangeAlias(hardwareId, token, alias.Alias);
        return Ok();
    }

    [HttpPost("{homeGuid}/rooms/{roomName}/addDevice")]
    public IActionResult AddDeviceToRoom(string homeGuid, string roomName,
        [FromHeader(Name = "Authorization")] string token, [FromBody] DeviceHardwareDto hardwareId)
    {
        _homeService.AddDeviceToRoom(homeGuid, roomName, hardwareId.Id, token);
        return Ok();
    }

    [HttpGet("userHomes")]
    public IActionResult GetUserHomes([FromHeader(Name = "Authorization")] string token)
    {
        var homes = _homeService.GetUserHomes(token);
        return Ok(homes);
    }
}
