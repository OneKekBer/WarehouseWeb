namespace WarehouseWeb.Business.Services.Interfaces;

public interface IAuthService
{
    public Task<string> Login(string username, string password);
    
    public Task Register(string username, string password, string email);
}