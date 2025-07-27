using WarehouseWeb.Data.Entities;

namespace WarehouseWeb.Business.Other.Interfaces;

public interface IJwtProvider
{
    public string GenerateToken(UserEntity user);
}