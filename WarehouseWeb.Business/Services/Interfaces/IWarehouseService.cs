using WarehouseWeb.Business.Common;
using WarehouseWeb.Business.Dto;

namespace WarehouseWeb.Business.Services.Interfaces;

public interface IWarehouseService
{
    public Task<Result<Guid>> Create(CreateWarehouseRequest request, 
        CancellationToken cancellationToken = default);
}