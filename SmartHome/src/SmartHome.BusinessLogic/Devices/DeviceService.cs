using System.Security.Authentication;
using DeviceImporter.Abstractions;
using Microsoft.IdentityModel.Tokens;
using ModeloValidador.Abstracciones;
using SmartHome.BusinessLogic.Companies.Repositories;
using SmartHome.BusinessLogic.Devices.DTOs;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes.Repositories;
using SmartHome.BusinessLogic.Sessions.Repositories;
using SmartHome.BusinessLogic.Users.Entities;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Utility;
using SmartHome.BusinessLogic.Utility.AssemblyLoaders;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.BusinessLogic.Devices;

public class DeviceService : IDeviceService
{
    private readonly IDeviceRepository _deviceRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IHomeRepository _homeRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAssemblyLoader<IModeloValidador> _assemblyLoader;
    private readonly IAssemblyLoader<IDeviceImporter> _deviceImporterLoader;

    public DeviceService(IDeviceRepository deviceRepository, ISessionRepository sessionRepository,
        ICompanyRepository companyRepository, IHomeRepository homeRepository, IUserRepository userRepository,
        IAssemblyLoader<IModeloValidador> assemblyLoader, IAssemblyLoader<IDeviceImporter> deviceImporterLoader)
    {
        _deviceRepository = deviceRepository;
        _sessionRepository = sessionRepository;
        _companyRepository = companyRepository;
        _homeRepository = homeRepository;
        _userRepository = userRepository;
        _assemblyLoader = assemblyLoader;
        _deviceImporterLoader = deviceImporterLoader;
    }

    public void RegisterCamera(string token, CreateCameraArgs args, string id = "")
    {
        var loggedUser = GetUserFromSession(token);
        var hasPermission = UserHasPermission(token, Permit.CreateCamera);
        if (!hasPermission)
        {
            throw new PermissionDeniedException("You do not have permission to register a camera");
        }

        if (loggedUser.IsIncomplete is true)
        {
            throw new InvalidOperationException("You need to complete your account in order to register a camera");
        }

        var validator = _assemblyLoader.GetImplementation(loggedUser.OwnedCompany!.ModelValidatorName);
        if (!validator.EsValido(args.Model))
        {
            throw new ArgumentException("Device model does not meet the required validation.");
        }

        var deviceType = _deviceRepository.GetDeviceTypeById(DeviceType.Camera);

        Camera camera = new Camera();

        if (id.IsNullOrEmpty())
        {
            camera = new Camera(args, deviceType!, loggedUser.OwnedCompany!);
        }
        else
        {
            camera = new Camera(args, deviceType!, loggedUser.OwnedCompany!, id);
        }

        loggedUser.OwnedCompany!.AddDevice(camera);

        _deviceRepository.AddDevice(camera);

        _companyRepository.UpdateCompany(loggedUser.OwnedCompany!);
    }

    public void RegisterWindowSensor(string token, CreateWindowSensorArgs args, string id = "")
    {
        var loggedUser = GetUserFromSession(token);
        var hasPermission = loggedUser.Role.HasPermission(Permit.CreateWindowSensor);
        if (!hasPermission)
        {
            throw new PermissionDeniedException("You do not have permission to register a window sensor");
        }

        if (loggedUser.IsIncomplete is true)
        {
            throw new InvalidOperationException(
                "You need to complete your account in order to register a window sensor");
        }

        var validator = _assemblyLoader.GetImplementation(loggedUser.OwnedCompany!.ModelValidatorName);
        if (!validator.EsValido(args.Model))
        {
            throw new ArgumentException("Device model does not meet the required validation.");
        }

        var deviceType = _deviceRepository.GetDeviceTypeById(DeviceType.WindowSensor);

        WindowSensor? sensor = new WindowSensor();

        if (id.IsNullOrEmpty())
        {
            sensor = new WindowSensor(args, deviceType!, loggedUser.OwnedCompany!);
        }
        else
        {
            sensor = new WindowSensor(args, deviceType!, loggedUser.OwnedCompany!, id);
        }

        loggedUser.OwnedCompany!.AddDevice(sensor);

        _deviceRepository.AddDevice(sensor);

        _companyRepository.UpdateCompany(loggedUser.OwnedCompany!);
    }

    public void RegisterLamp(string token, CreateLampArgs args, string id = "")
    {
        var loggedUser = GetUserFromSession(token);
        var hasPermission = loggedUser.Role.HasPermission(Permit.CreateLamp);
        if (!hasPermission)
        {
            throw new PermissionDeniedException("You do not have permission to register a lamp");
        }

        if (loggedUser.IsIncomplete is true)
        {
            throw new InvalidOperationException("You need to complete your account in order to register a lamp");
        }

        var validator = _assemblyLoader.GetImplementation(loggedUser.OwnedCompany!.ModelValidatorName);
        if (!validator.EsValido(args.Model))
        {
            throw new ArgumentException("Device model does not meet the required validation.");
        }

        var deviceType = _deviceRepository.GetDeviceTypeById(DeviceType.Lamp);

        Lamp lamp = new Lamp();

        if (id.IsNullOrEmpty())
        {
            lamp = new Lamp(args, deviceType!, loggedUser.OwnedCompany!);
        }
        else
        {
            lamp = new Lamp(args, deviceType!, loggedUser.OwnedCompany!, id);
        }

        loggedUser.OwnedCompany?.AddDevice(lamp);

        _deviceRepository.AddDevice(lamp);

        _companyRepository.UpdateCompany(loggedUser.OwnedCompany!);
    }

    public void RegisterMovementSensor(string token, CreateMovementSensorArgs args, string id = "")
    {
        var loggedUser = GetUserFromSession(token);
        var hasPermission = loggedUser.Role.HasPermission(Permit.CreateMovementSensor);
        if (!hasPermission)
        {
            throw new PermissionDeniedException("You do not have permission to register a movement sensor");
        }

        if (loggedUser.IsIncomplete is true)
        {
            throw new InvalidOperationException(
                "You need to complete your account in order to register a movement sensor");
        }

        var validator = _assemblyLoader.GetImplementation(loggedUser.OwnedCompany!.ModelValidatorName);
        if (!validator.EsValido(args.Model))
        {
            throw new ArgumentException("Device model does not meet the required validation.");
        }

        var deviceType = _deviceRepository.GetDeviceTypeById(DeviceType.MovementSensor);

        MovementSensor sensor = new MovementSensor();

        if (id.IsNullOrEmpty())
        {
            sensor = new MovementSensor(args, deviceType!, loggedUser.OwnedCompany!);
        }
        else
        {
            sensor = new MovementSensor(args, deviceType!, loggedUser.OwnedCompany!, id);
        }

        loggedUser.OwnedCompany?.AddDevice(sensor);

        _deviceRepository.AddDevice(sensor);

        _companyRepository.UpdateCompany(loggedUser.OwnedCompany!);
    }

    private List<Device> GetFilteredPaginatedDevices(int pageNumber, int pageSize, DeviceFilters filters)
    {
        return _deviceRepository.GetFilteredPaginatedDevices(pageNumber, pageSize, d =>
            (filters.Name == null || d.Name!.Contains(filters.Name)) &&
            (filters.Model == null || d.Model.Value.Contains(filters.Model)) &&
            (filters.CompanyName == null || d.Company!.Name!.Contains(filters.CompanyName)) &&
            (filters.DeviceType == null || d.Type.Type.Contains(filters.DeviceType)));
    }

    public PaginatedResult<DeviceItemDto> GetPaginatedDevices(string token, DeviceFilters filters, int page = 1,
        int pageSize = 10)
    {
        var totalRecords = GetTotalRecords(filters);

        var filteredPaginatedDevices = GetFilteredPaginatedDevices(page, pageSize, filters);
        var parsedDevices = filteredPaginatedDevices
            .Select(d => new DeviceItemDto(d)).ToList();

        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

        return new PaginatedResult<DeviceItemDto>
        {
            Records = parsedDevices,
            TotalRecords = totalRecords,
            PageNumber = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public List<string> GetDeviceTypes()
    {
        List<DeviceType> var = _deviceRepository.GetDeviceTypes();
        if (var == null)
        {
            return [];
        }

        return var.Select(x => x.Type).ToList();
    }

    public void SendNotification(string hardware, NotificationTypes notificationType)
    {
        var home = _homeRepository.GetHomeByHardware(Guid.Parse(hardware));
        if (home is null)
        {
            throw new ArgumentException("The device is not associated with any home");
        }

        var associatedDevice = home.AssociatedDevices.FirstOrDefault(x => x.HardwareId == Guid.Parse(hardware));

        if (!associatedDevice!.IsConnected)
        {
            throw new Exception("The device is offline");
        }

        ArgumentNullException.ThrowIfNull(notificationType);
        foreach (var ah in home.Members)
        {
            if (ah.IsOwner || ah.Permits.Exists(x => x.Permit.Id == Guid.Parse("3aed758a-a421-40a0-8d99-58b6abb385a5")))
            {
                var user = _userRepository.GetById(ah.UserId);
                var notification = new Notification(home, notificationType, associatedDevice);
                user?.Notifications.Add(notification);
                _userRepository.AddNotification(notification);
                _userRepository.UpdateUser(user!);
            }
        }
    }

    public void ChangeState(string hardwareId, DeviceState state)
    {
        var home = _homeRepository.GetHomeByHardware(Guid.Parse(hardwareId));
        if (home is null)
        {
            throw new ArgumentException("The device is not associated with any home");
        }

        var device = home.AssociatedDevices.FirstOrDefault(x => x.HardwareId == Guid.Parse(hardwareId));
        if (!device.IsConnected)
        {
            throw new Exception("The device is offline");
        }

        device.State = state;
        _homeRepository.Update(home);
    }

    public void ConnectDevice(string hardwareId)
    {
        var home = _homeRepository.GetHomeByHardware(Guid.Parse(hardwareId));
        if (home is null)
        {
            throw new ArgumentException("The device is not associated with any home");
        }

        var device = home.AssociatedDevices.FirstOrDefault(x => x.HardwareId == Guid.Parse(hardwareId));
        device.IsConnected = true;

        _homeRepository.Update(home);
    }

    public void DisconnectDevice(string hardwareId)
    {
        var home = _homeRepository.GetHomeByHardware(Guid.Parse(hardwareId));
        if (home is null)
        {
            throw new ArgumentException("The device is not associated with any home");
        }

        var device = home.AssociatedDevices.FirstOrDefault(x => x.HardwareId == Guid.Parse(hardwareId));
        device.IsConnected = false;
        _homeRepository.Update(home);
    }

    public List<string> GetDeviceImporters()
    {
        return _deviceImporterLoader.GetImplementations();
    }

    public Dictionary<string, string> GetDeviceImporterParameters(string className)
    {
        return _deviceImporterLoader.GetImplementation(className).GetRequiredParameters();
    }

    public void ImportDevices(string token, Dictionary<string, object> parameters, string className)
    {
        _ = GetUserFromSession(token);
        var hasPermission = UserHasAllPermissions(token);

        if (!hasPermission)
        {
            throw new PermissionDeniedException("You do not have permission to import devices");
        }

        _deviceImporterLoader.GetImplementations();
        var importer = _deviceImporterLoader.GetImplementation(className);

        importer.SetData(parameters);

        var devices = importer.Import();

        foreach (var device in devices)
        {
            if (device.Type.IsNullOrEmpty())
            {
                throw new ArgumentException("Invalid device type");
            }

            // no dio tiempo a factory pero sabemos que se podria implementar

            switch (device.Type)
            {
                case "Camera":
                    RegisterCamera(token, new CreateCameraArgs(device), device.Id);
                    break;
                case "Lamp":
                    RegisterLamp(token, new CreateLampArgs(device), device.Id);
                    break;
                case "MovementSensor":
                    RegisterMovementSensor(token, new CreateMovementSensorArgs(device), device.Id);
                    break;
                case "WindowSensor":
                    RegisterWindowSensor(token, new CreateWindowSensorArgs(device), device.Id);
                    break;
                default:
                    throw new ArgumentException("Invalid device type");
            }
        }
    }

    #region auxiliary validation methods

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

    private bool UserHasAllPermissions(string token)
    {
        var loggedUser = GetUserFromSession(token);
        return loggedUser.Role.HasPermission(Permit.CreateCamera) &&
               loggedUser.Role.HasPermission(Permit.CreateLamp) &&
               loggedUser.Role.HasPermission(Permit.CreateMovementSensor) &&
               loggedUser.Role.HasPermission(Permit.CreateWindowSensor);
    }

    private int GetTotalRecords(DeviceFilters filters)
    {
        return _deviceRepository.GetFilteredDevicesCount(d =>
            (filters.Name == null || d.Name!.Contains(filters.Name)) &&
            (filters.Model == null || d.Model.Value.Contains(filters.Model)) &&
            (filters.CompanyName == null || d.Company!.Name!.Contains(filters.CompanyName)) &&
            (filters.DeviceType == null || d.Type.Type.Contains(filters.DeviceType)));
    }

    #endregion
}
