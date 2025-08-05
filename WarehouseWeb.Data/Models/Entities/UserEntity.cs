using Microsoft.AspNetCore.Identity;

namespace WarehouseWeb.Data.Models.Entities;

public class UserEntity : IdentityUser<Guid> 
{
    public IList<OrderEntity> Orders { get; set; } = [];
    
    private UserEntity(Guid id, string username, string email, string passwordHash)
    {
        Id = id;
        UserName = username;
        Email = email;
        PasswordHash = passwordHash;
    }

    public UserEntity() { }
    
    public static UserEntity Create(Guid id, string name, string email, string passwordHash)
    {
        if(string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("User name cannot be empty");
     
        if(string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("PasswordHash name cannot be empty");

        if(string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty");
        
        return new UserEntity(id, name, email, passwordHash);
    }
}