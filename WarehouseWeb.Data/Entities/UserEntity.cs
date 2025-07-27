using WarehouseWeb.Data.Entities.Base;

namespace WarehouseWeb.Data.Entities;

public class UserEntity : Entity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string HashedPassword { get; set; } = string.Empty;
    
    private UserEntity(Guid id, string username, string email, string hashedPassword)
    {
        Id = id;
        Username = username;
        Email = email;
        HashedPassword = hashedPassword;
    }
    
    public static UserEntity Create(Guid id, string name, string email, string hashedPassword)
    {
        return new UserEntity(id, name, email, hashedPassword);
    }
}