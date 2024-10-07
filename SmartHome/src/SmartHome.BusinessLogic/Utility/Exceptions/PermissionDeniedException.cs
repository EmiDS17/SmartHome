namespace SmartHome.BusinessLogic.Utility.Exceptions;

public class PermissionDeniedException : Exception
{
    public PermissionDeniedException(string message)
        : base(message)
    {
    }
}
