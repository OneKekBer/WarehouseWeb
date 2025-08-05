using WarehouseWeb.Data.Models.Entities;
using WarehouseWeb.Data.Repositories.Interfaces.Base;

namespace WarehouseWeb.Data.Repositories.Interfaces;

public interface IUserRepository : IRepository<UserEntity>
{
    public Task<UserEntity?> GetByUsername(string username, CancellationToken cancellationToken = default);
}