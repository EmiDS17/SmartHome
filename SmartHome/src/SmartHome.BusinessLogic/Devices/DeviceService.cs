using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Devices;

public class DeviceService
{
    private readonly IDeviceRepository _deviceRepository;
    private readonly ISessionRepository _sessionRepository;

    public DeviceService(IDeviceRepository deviceRepository, ISessionRepository sessionRepository)
    {
        _deviceRepository = deviceRepository;
        _sessionRepository = sessionRepository;
    }

    public void RegisterCamera(string token, string name, string model, string description, List<string> photos,
        bool supportsMotionDetection, bool supportsPersonDetection)
    {
        var loggedUser = _sessionRepository.GetSessionByToken(token).User;
        var hasPermission = loggedUser.Role.HasPermission(Permit.CreateCamera);
        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You do not have permission to register a camera");
        }

        if (loggedUser.IsIncomplete is true)
        {
            throw new InvalidOperationException("You need to complete your account in order to register a camera");
        }
    }
}
