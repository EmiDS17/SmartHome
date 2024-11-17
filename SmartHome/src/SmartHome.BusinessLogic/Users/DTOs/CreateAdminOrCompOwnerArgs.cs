namespace SmartHome.BusinessLogic.Users.DTOs;

public record CreateAdminOrCompanyOwnerArgs : CreateUserArgs
{
    public bool Is { get; set; }
    
    public CreateAdminOrCompanyOwnerArgs(string firstName, string lastName, string email, string password) : base(firstName, lastName, email, password)
    {
    }
}
