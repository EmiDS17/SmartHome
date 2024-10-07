using Microsoft.AspNetCore.Mvc;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.DTOs;

namespace SmartHome.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeviceController : ControllerBase
{
    private readonly DeviceService _deviceService;

    public DeviceController(DeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    [HttpPost]
    public IActionResult RegisterCamera([FromHeader] string token, [FromBody] CreateCameraArgs deviceArgs)
    {
        _deviceService.RegisterCamera(token, deviceArgs);
        return Ok();
    }

    [HttpPost]
    public IActionResult RegisterSensor([FromHeader] string token, [FromBody] CreateSensorArgs deviceArgs)
    {
        _deviceService.RegisterSensor(token, deviceArgs);
        return Ok();
    }
}
