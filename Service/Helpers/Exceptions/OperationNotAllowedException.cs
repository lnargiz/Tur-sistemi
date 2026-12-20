namespace Service.Helpers.Exceptions;

public class OperationNotAllowedException : AppException
{
    public OperationNotAllowedException(string message) : base(message)
    {
    }
}