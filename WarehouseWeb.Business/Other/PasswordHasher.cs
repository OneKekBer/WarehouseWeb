namespace WarehouseWeb.Business.Other;

public static class PasswordHasher
{
    public static string Generate(string password) => BCrypt.Net.BCrypt.EnhancedHashPassword(password);
    
    public static bool Verify(string hashedPassword, string password) => BCrypt.Net.BCrypt.EnhancedVerify(password, hashedPassword);
}