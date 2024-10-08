using Microsoft.AspNetCore.Mvc;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.WebApi.Filters;

namespace SmartHome.WebApi.Controllers;

[ServiceFilter(typeof(ControllerExceptionFilter))]
[ApiController]
[Route("api/[controller]")]
public class DeviceController : ControllerBase
{
    private readonly DeviceService _deviceService;

    public DeviceController(DeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    [HttpPost("camera")]
    public IActionResult RegisterCamera([FromHeader] string token, [FromBody] CreateCameraArgs deviceArgs)
    {
        _deviceService.RegisterCamera(token, deviceArgs);
        return Ok();
    }

    [HttpPost("sensor")]
    public IActionResult RegisterSensor([FromHeader] string token, [FromBody] CreateSensorArgs deviceArgs)
    {
        _deviceService.RegisterSensor(token, deviceArgs);
        return Ok();
    }

    public object SendNotification([FromBody] string hardwareId, [FromBody] NotificationTypes notificationType)
    {
        _deviceService.SendNotification(hardwareId, notificationType);
        return Ok();
    }
}
