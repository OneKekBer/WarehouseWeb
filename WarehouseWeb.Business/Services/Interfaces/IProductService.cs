using WarehouseWeb.Business.Common;
using WarehouseWeb.Business.Dto;

namespace WarehouseWeb.Business.Services.Interfaces;

public interface IProductService
{
    public Task<Result> RegisterProduct(RegisterProductRequest request,
        CancellationToken cancellationToken = default);
}