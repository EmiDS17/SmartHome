namespace SmartHome.BusinessLogic.Companies.DTOs;

public record ModelValidatorListDto
{
    public List<string> ModelValidators { get; set; }

    public ModelValidatorListDto(List<string> modelValidators)
    {
        ModelValidators = modelValidators;
    }
}
