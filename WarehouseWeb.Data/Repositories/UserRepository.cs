
using Microsoft.EntityFrameworkCore;
using WarehouseWeb.Data.Models.Entities;
using WarehouseWeb.Data.Repositories.Interfaces;

namespace WarehouseWeb.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DatabaseContext _databaseContext;

    public UserRepository(DatabaseContext databaseContext)
    {
        _databaseContext = databaseContext;
    }

    public async Task Add(UserEntity entity, CancellationToken cancellationToken = default)
    {
        await _databaseContext.Users.AddAsync(entity, cancellationToken);
        await _databaseContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserEntity?> GetById(Guid id, 
        CancellationToken cancellationToken = default)
    {
        return await _databaseContext.Users
            .FirstOrDefaultAsync(e => e.Id == id, 
                cancellationToken);
    }

    public Task<IList<UserEntity>> GetAll(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<UserEntity?> GetByUsername(string username, CancellationToken cancellationToken = default)
    {
        return await _databaseContext.Users
            .FirstOrDefaultAsync(e => e.UserName == username, 
                cancellationToken);
    }
}