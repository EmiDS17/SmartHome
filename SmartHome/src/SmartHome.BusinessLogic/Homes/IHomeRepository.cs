using SmartHome.BusinessLogic.Homes.Entities;

namespace SmartHome.BusinessLogic.Homes;

public interface IHomeRepository
{
    void Add(Home home);
    Home GetById(Guid homeGuid);
}
