namespace WarehouseWeb.Business.Common.Exceptions;

public class InvalidUsernameOrPasswordException : Exception
{
    public InvalidUsernameOrPasswordException(string message) : base(message) { }
}