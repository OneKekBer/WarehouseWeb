namespace WarehouseWeb.Business.Common;

public class Error
{
    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }

    private Error(string code, string message, ErrorType type)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(message))
            throw new ArgumentNullException("Invalid error");

        Code = code;
        Message = message;
        Type = type;
    }

    public static Error Validation(string code, string message)
        => new Error(code, message, ErrorType.Validation);
    
    public static Error Conflict(string code, string message)
        => new Error(code, message, ErrorType.Conflict);
    
    public static Error Argument(string code, string message)
        => new Error(code, message, ErrorType.ArgumentError);
}

public enum ErrorType
{
    Failure = 0,
    NotFound = 1,
    Validation = 2,
    Conflict = 3,
    AccessUnAuthorized = 4,
    AccessForbidden = 5,
    ArgumentError = 6,
}