namespace Service.Helpers.Exceptions;

public class InsufficientSeatsException : AppException
{
    public InsufficientSeatsException(string message) : base(message)
    {
    }
}