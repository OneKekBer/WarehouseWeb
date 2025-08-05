using WarehouseWeb.Data.Models.Entities;
using WarehouseWeb.Data.Repositories.Interfaces.Base;

namespace WarehouseWeb.Data.Repositories.Interfaces;

public interface IProductRepository : IRepository<ProductEntity>
{
    public Task<IList<ProductEntity>> GetAll(int size, int currentPage, CancellationToken cancellationToken = default);
    public Task<ProductEntity?> Get(string productName, Guid productId, CancellationToken cancellationToken = default);
}