using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.WebApi.Filters;

namespace SmartHome.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[ControllerExceptionFilter]
public class DeviceController : ControllerBase
{
    private readonly IDeviceService _deviceService;
    private readonly IMemoryCache _cache;
    private static readonly string DeviceTypesCacheKey = "deviceTypes";

    public DeviceController(IDeviceService deviceService, IMemoryCache cache)
    {
        _deviceService = deviceService;
        _cache = cache;
    }

    [HttpPost("camera")]
    public IActionResult RegisterCamera([FromHeader(Name = "Authorization")] string token,
        [FromBody] CreateCameraArgs deviceArgs)
    {
        _deviceService.RegisterCamera(token, deviceArgs);
        return Ok();
    }

    [HttpPost("windowSensor")]
    public IActionResult RegisterWindowSensor([FromHeader(Name = "Authorization")] string token,
        [FromBody] CreateWindowSensorArgs deviceArgs)
    {
        _deviceService.RegisterWindowSensor(token, deviceArgs);
        return Ok();
    }

    [HttpPost("movementSensor")]
    public IActionResult RegisterMovementSensor([FromHeader(Name = "Authorization")] string token,
        [FromBody] CreateMovementSensorArgs deviceArgs)
    {
        _deviceService.RegisterMovementSensor(token, deviceArgs);
        return Ok();
    }

    [HttpPost("lamp")]
    public IActionResult RegisterLamp([FromHeader(Name = "Authorization")] string token,
        [FromBody] CreateLampArgs deviceArgs)
    {
        _deviceService.RegisterLamp(token, deviceArgs);
        return Ok();
    }

    [HttpPost("sendNotification/{hardwareId}")]
    public IActionResult SendNotification(string hardwareId, [FromBody] NotificationTypes notificationType)
    {
        _deviceService.SendNotification(hardwareId, notificationType);
        return Ok();
    }

    [HttpGet("pdevices")]
    public IActionResult GetPaginatedFilteredDevices([FromHeader(Name = "Authorization")] string token,
        [FromQuery] DeviceFilters filters,
        [FromQuery] int page, [FromQuery] int pageSize)
    {
        var result = _deviceService.GetPaginatedDevices(token, filters, page, pageSize);
        return Ok(result);
    }

    [HttpGet("deviceTypes")]
    public IActionResult GetDeviceTypes()
    {
        if (!_cache.TryGetValue(DeviceTypesCacheKey, out List<string>? deviceTypes))
        {
            deviceTypes = _deviceService.GetDeviceTypes();

            if (deviceTypes == null || deviceTypes.Count == 0)
            {
                return NotFound("No device types found.");
            }

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(60));

            _cache.Set(DeviceTypesCacheKey, deviceTypes, cacheOptions);
        }

        return Ok(deviceTypes);
    }

    [HttpPatch("disconnectDevice/{hardwareId}")]
    public IActionResult DisconnectDevice(string hardwareId)
    {
        _deviceService.DisconnectDevice(hardwareId);
        return Ok();
    }

    [HttpPatch("connectDevice/{hardwareId}")]
    public IActionResult ConnectDevice(string hardwareId)
    {
        _deviceService.ConnectDevice(hardwareId);
        return Ok();
    }

    [HttpPatch("changeState/{hardwareId}")]
    public IActionResult ChangeState(string hardwareId, [FromBody] DeviceState state)
    {
        _deviceService.ChangeState(hardwareId, state);
        return Ok();
    }

    [HttpGet("importers")]
    public IActionResult GetDeviceImporters()
    {
        var importers = _deviceService.GetDeviceImporters();
        return Ok(importers);
    }

    [HttpGet("importers/{className}/getParameters")]
    public IActionResult GetImporterParameters(string className)
    {
        var parameters = _deviceService.GetDeviceImporterParameters(className);
        return Ok(parameters);
    }

    [HttpPost("importers/{className}/importDevices")]
    public IActionResult ImportDevices([FromHeader(Name = "Authorization")] string token,
        [FromBody] Dictionary<string, object> parameters, string className)
    {
        parameters.TryGetValue("parameters", out var path);
        var json = JsonSerializer.Serialize(path);
        var deserializedParameters = JsonSerializer.Deserialize<Dictionary<string, object>>(json);

        _deviceService.ImportDevices(token, deserializedParameters!, className);
        return Ok();
    }
}
