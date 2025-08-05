namespace WarehouseWeb.Data.Repositories.Interfaces.Base;

public interface IRepository<T> where T : class
{
    public Task Add(T entity, CancellationToken cancellationToken = default);
    public Task<T?> GetById(Guid id, CancellationToken cancellationToken = default);
    public Task<IList<T>> GetAll(CancellationToken cancellationToken = default);
    //public Task Delete(T entity);
    //public Task Update(T entity);
}