using System.Text.Json.Serialization;

namespace SmartHome.BusinessLogic.Users.DTOs;

public record CreateAdminOrCompOwnerArgs : CreateUserArgs
{
    [JsonPropertyName("homeOwner")]
    public bool ActAsHomeOwner { get; set; }

    public CreateAdminOrCompOwnerArgs(string firstName, string lastName, string email, string password,
        bool actAsHomeOwner)
        : base(firstName, lastName, email, password)
    {
        ActAsHomeOwner = actAsHomeOwner;
    }
}
