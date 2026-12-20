namespace Service.Helpers.Exceptions;

public class AlreadyExistException : AppException
{
    public AlreadyExistException(string message) : base(message)
    {
    }
}