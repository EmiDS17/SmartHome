using SmartHome.BusinessLogic.Homes.Entities;

namespace SmartHome.BusinessLogic.Homes.Repositories;

public interface IHomeRepository
{
    void Add(Home home);

    void AddAssociatedDevice(AssociatedDevice associatedDevice);
    Home? GetById(Guid homeGuid);
    bool Exists(Guid homeGuid);
    void Delete(Guid home);
    void Update(Home home);
    HomePermit? GetHomePermitById(Guid permitGuid);
    Home? GetHomeByHardware(Guid hardwareId);

    void UpdateAssociatedDevice(AssociatedDevice associatedDevice);
}
