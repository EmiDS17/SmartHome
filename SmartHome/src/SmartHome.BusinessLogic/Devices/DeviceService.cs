using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Devices;

public class DeviceService
{
    private readonly IDeviceRepository _deviceRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly ICompanyRepository _companyRepository;

    public DeviceService(IDeviceRepository deviceRepository, ISessionRepository sessionRepository,
        ICompanyRepository companyRepository)
    {
        _deviceRepository = deviceRepository;
        _sessionRepository = sessionRepository;
        _companyRepository = companyRepository;
    }

    public void RegisterCamera(string token, string name, string model, string description, List<string> photos,
        bool supportsMotionDetection, bool supportsPersonDetection)
    {
        var loggedUser = GetUserFromSession(token);
        var hasPermission = UserHasPermission(token, Permit.CreateCamera);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to register a camera");
        }

        if (loggedUser.IsIncomplete is true)
        {
            throw new InvalidOperationException("You need to complete your account in order to register a camera");
        }

        var camera = new Camera(name, model, description, photos, loggedUser.OwnedCompany,
            supportsMotionDetection, supportsPersonDetection);
        loggedUser.OwnedCompany?.AddDevice(camera);

        _deviceRepository.AddDevice(camera);
        _companyRepository.UpdateCompany(loggedUser.OwnedCompany!);
    }

    public void RegisterSensor(string token, string name, string model, string description, List<string> photos)
    {
        var loggedUser = _sessionRepository.GetSessionByToken(token).User;
        var hasPermission = loggedUser.Role.HasPermission(Permit.CreateSensor);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to register a sensor");
        }

        if (loggedUser.IsIncomplete is true)
        {
            throw new InvalidOperationException("You need to complete your account in order to register a sensor");
        }

        var sensor = new Sensor(name, model, description, loggedUser.OwnedCompany!, photos);
        loggedUser.OwnedCompany?.AddDevice(sensor);

        _deviceRepository.AddDevice(sensor);
        _companyRepository.UpdateCompany(loggedUser.OwnedCompany!);
    }

    #region auxiliary validation methods

    private User GetUserFromSession(string token)
    {
        var session = _sessionRepository.GetSessionByToken(token);
        if (session is null)
        {
            throw new UnauthorizedAccessException("Invalid session or token.");
        }

        return session.User;
    }

    private bool UserHasPermission(string token, Permit permit)
    {
        var loggedUser = GetUserFromSession(token);
        return loggedUser.Role.HasPermission(permit);
    }

    #endregion
}
