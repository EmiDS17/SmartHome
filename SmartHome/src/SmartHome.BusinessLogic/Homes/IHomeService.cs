using SmartHome.BusinessLogic.Homes.Entities;

namespace SmartHome.BusinessLogic.Homes;

public interface IHomeService
{
    Home Create(CreateHomeArgs args);
}
