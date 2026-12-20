namespace Service.Helpers.Exceptions;

public class EmptyListException : AppException
{
    public EmptyListException(string message) : base(message)
    {
    }
}