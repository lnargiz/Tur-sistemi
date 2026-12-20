namespace TourApp.Helpers.Exceptions;

public class InputCancelledException : Exception
{
    public InputCancelledException(string message) : base(message)
    {
    }
}