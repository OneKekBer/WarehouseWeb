using Microsoft.EntityFrameworkCore;
using WarehouseWeb.Data.Models.Entities;
using WarehouseWeb.Data.Repositories.Interfaces;

namespace WarehouseWeb.Data.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly DatabaseContext _context;

    public ProductRepository(DatabaseContext context)
    {
        _context = context;
    }

    public async Task Add(ProductEntity entity, 
        CancellationToken cancellationToken = default)
    {
        await _context.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<ProductEntity?> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = _context.Products
            .FirstOrDefaultAsync(p => p.Id == id, 
                cancellationToken);
        return entity;
    }

    public async Task<IList<ProductEntity>> GetAll(CancellationToken cancellationToken = default)
    {
        return await _context.Products.ToListAsync(cancellationToken); 
    }

    public async Task<IList<ProductEntity>> GetAll(int size, int currentPage, CancellationToken cancellationToken = default)
    {
        var query = _context.Products.AsQueryable();

        var products = await query
            .Skip((currentPage - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return products;
    }

    public Task<ProductEntity?> Get(string productName, Guid productId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}