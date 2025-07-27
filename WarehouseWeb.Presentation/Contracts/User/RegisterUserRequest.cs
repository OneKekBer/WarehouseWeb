namespace WarehouseWeb.Presentation.Contracts.User;

public record RegisterUserRequest(string Username, string Password, string Email);