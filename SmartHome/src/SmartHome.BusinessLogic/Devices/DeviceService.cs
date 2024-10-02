using SmartHome.BusinessLogic.Sessions;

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
    }
}
