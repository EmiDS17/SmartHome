using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Homes.Entities;

public class MemberInfoDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Photo { get; set; }
    public List<string> Permits { get; set; }

    public MemberInfoDto(User user, List<HomePermit> permits)
    {
        ArgumentNullException.ThrowIfNull(user);

        Name = user.FirstName!;
        Email = user.Email!;
        Photo = user.Photo!;
        Permits = permits.Select(x => x.Name).ToList();
    }
}
