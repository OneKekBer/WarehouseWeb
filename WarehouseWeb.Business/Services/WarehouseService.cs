using Microsoft.EntityFrameworkCore;
using WarehouseWeb.Business.Common;
using WarehouseWeb.Business.Dto;
using WarehouseWeb.Business.Services.Interfaces;
using WarehouseWeb.Data;
using WarehouseWeb.Data.Models.Entities;
using WarehouseWeb.Data.Models.ValueObjects;

namespace WarehouseWeb.Business.Services;

public class WarehouseService : IWarehouseService
{
    //i dont think now i need repository
    private readonly DatabaseContext _context;

    public WarehouseService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Create(CreateWarehouseRequest request, CancellationToken cancellationToken = default)
    {
        var coordinates = new Coordinates(request.Latitude, request.Longitude);
        
        var oldWarehouse = await _context.Warehouses
            .FirstOrDefaultAsync(w => w.Address == request.Address 
                                      || w.Name == request.Name 
                                      || w.Coordinates.Equals(coordinates),
                cancellationToken);
        
        if(oldWarehouse is not null)
            return Result<Guid>.Failure(Error.Argument("Warehouse.AlreadyExists", "Warehouse already exists"));
            
        var warehouse = WarehouseEntity.Create(Guid.NewGuid(), request.Name,
            new Capacity(request.Weight, request.Volume), request.Address, request.IsActive, coordinates);

        await _context.Warehouses.AddAsync(warehouse, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        
        return Result<Guid>.Success(warehouse.Id);
    }

    public async Task<Result<IList<WarehouseEntity>>> GetAll(CancellationToken cancellationToken = default)
    {
        var warehouses = await _context.Warehouses.ToListAsync(cancellationToken);

        return Result<IList<WarehouseEntity>>.Success(warehouses);
    }
}