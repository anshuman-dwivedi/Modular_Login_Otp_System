namespace Orders.Application.Exceptions;

public class ConcurrencyException : AppException
{
    public ConcurrencyException(string message)
        : base(message, 409)
    {
    }
}
