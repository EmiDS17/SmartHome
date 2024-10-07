namespace SmartHome.BusinessLogic.Utility.Exceptions;

public class DataAccessException : Exception
{
    public DataAccessException(string message)
        : base(message)
    {
    }
}
