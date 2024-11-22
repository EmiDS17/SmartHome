using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.BusinessLogic.Homes.DTOs;

public class MemberInfoDto
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Photo { get; set; } = null!;
    public List<string> Permits { get; set; } = null!;

    public MemberInfoDto(User? user, List<HomePermitAssociation?> permits)
    {
        Id = user.Id.ToString();
        Name = user.FirstName;
        Email = user.Email;
        Photo = user.Photo;
        Permits = permits.Select(x => x.Permit.Name).ToList();
    }
}
