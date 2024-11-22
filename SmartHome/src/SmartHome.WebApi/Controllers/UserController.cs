using Microsoft.AspNetCore.Mvc;
using SmartHome.BusinessLogic.Sessions.DTOs;
using SmartHome.BusinessLogic.Users.DTOs;
using SmartHome.BusinessLogic.Users.Services;
using SmartHome.WebApi.Filters;

namespace SmartHome.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[ControllerExceptionFilter]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("homeOwner")]
    public IActionResult RegisterAsHomeOwner(CreateUserArgs userArgs)
    {
        _userService.RegisterAsHomeOwner(userArgs);
        return Ok();
    }

    [HttpPost("logIn")]
    public IActionResult LogInAsHomeOwner([FromBody] LoginRequest args)
    {
        var token = _userService.LogInAsHomeOwner(args.Email, args.Password);
        return Ok(token);
    }

    [HttpPost("adminAccount")]
    public IActionResult CreateAdminAccount([FromHeader(Name = "Authorization")] string token,
        [FromBody] CreateAdminOrCompOwnerArgs userArgs)
    {
        _userService.CreateAdminAccount(token, userArgs);
        return Ok();
    }

    [HttpPost("companyOwner")]
    public IActionResult CreateCompanyOwnerAccount([FromHeader(Name = "Authorization")] string token,
        [FromBody] CreateAdminOrCompOwnerArgs userArgs)
    {
        _userService.CreateCompanyOwnerAccount(token, userArgs);
        return Ok();
    }

    [HttpGet("paginated")]
    public IActionResult GetPaginatedAccounts([FromHeader(Name = "Authorization")] string token,
        [FromQuery] PaginatedAccountsArgs args)
    {
        var users = _userService.GetPaginatedAccounts(token, args);
        return Ok(users);
    }

    [HttpDelete("admin/{email}")]
    public IActionResult DeleteAdminAccount([FromHeader(Name = "Authorization")] string token, string email)
    {
        _userService.DeleteAdminAccount(token, email);
        return Ok();
    }

    [HttpGet("notifications")]
    public IActionResult GetNotifications([FromHeader(Name = "Authorization")] string token,
        [FromQuery] NotificationFilterParams filterParams)
    {
        var notifications = _userService.GetNotifications(token, filterParams);
        return Ok(notifications);
    }

    [HttpPost("notifications/{notificationId}/read")]
    public IActionResult MarkNotificationAsRead([FromHeader(Name = "Authorization")] string token,
        string notificationId)
    {
        _userService.MarkNotificationAsRead(token, notificationId);
        return Ok();
    }
}
