namespace BLL.Infrastructure;

public class ValidationException : Exception
{
    // Property to store which field caused the error
    public string Property { get; private set; }

    public ValidationException(string message, string prop = "") : base(message)
    {
        Property = prop;
    }
}