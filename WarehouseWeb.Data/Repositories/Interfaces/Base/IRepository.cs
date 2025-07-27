using WarehouseWeb.Data.Entities.Base;

namespace WarehouseWeb.Data.Repositories.Base;

public interface IRepository<T> where T : Entity
{
    public Task Add(T entity);
    public Task<T?> GetById(Guid id);
}