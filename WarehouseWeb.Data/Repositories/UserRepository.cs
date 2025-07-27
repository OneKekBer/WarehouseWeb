
using Microsoft.EntityFrameworkCore;
using WarehouseWeb.Data.Entities;
using WarehouseWeb.Data.Repositories.Interfaces;

namespace WarehouseWeb.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DatabaseContext _databaseContext;

    public UserRepository(DatabaseContext databaseContext)
    {
        _databaseContext = databaseContext;
    }

    public async Task Add(UserEntity entity)
    {
        await _databaseContext.Users.AddAsync(entity);
        await _databaseContext.SaveChangesAsync();
    }

    public async Task<UserEntity?> GetById(Guid id)
    {
        return await _databaseContext.Users.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<UserEntity> GetByUsername(string username)
    {
        return await _databaseContext.Users.FirstOrDefaultAsync(e => e.Username == username);
    }
}