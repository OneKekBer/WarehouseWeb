using WarehouseWeb.Data.Entities;
using WarehouseWeb.Data.Repositories.Base;

namespace WarehouseWeb.Data.Repositories.Interfaces;

public interface IUserRepository : IRepository<UserEntity>
{
    public Task<UserEntity> GetByUsername(string username);
}