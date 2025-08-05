using Microsoft.EntityFrameworkCore;
using WarehouseWeb.Data.Models.Entities;
using WarehouseWeb.Data.Repositories.Interfaces;

namespace WarehouseWeb.Data.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly DatabaseContext _databaseContext;

    public CategoryRepository(DatabaseContext databaseContext)
    {
        _databaseContext = databaseContext;
    }

    public async Task Add(CategoryEntity entity, CancellationToken cancellationToken = default)
    {
        await _databaseContext.Categories.AddAsync(entity, cancellationToken);
        await _databaseContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<CategoryEntity?> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        return await _databaseContext.Categories
            .FirstOrDefaultAsync(c => c.Id == id,
                cancellationToken);
    }

    public async Task<IList<CategoryEntity>> GetAll(CancellationToken cancellationToken = default)
    {
        return await _databaseContext.Categories.ToListAsync(cancellationToken);
    }
}