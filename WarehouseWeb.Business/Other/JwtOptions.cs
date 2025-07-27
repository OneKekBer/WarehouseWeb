namespace WarehouseWeb.Business.Other;

public class JwtOptions
{
    public string SecretKey { get; set; } = string.Empty;
    public int ExpiresHours  { get; set; }
}