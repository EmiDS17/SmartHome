using SmartHome.BusinessLogic.Homes.Entities;

namespace SmartHome.BusinessLogic.Homes;

public interface IHomeService
{
    Home Create(CreateHomeArgs args);
    Home GetById(string homeGuid);
    void DeleteById(string homeGuid);

    void AddMember(string homeGuid, string userGuid);
}
