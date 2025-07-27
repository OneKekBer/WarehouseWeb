using Microsoft.EntityFrameworkCore;
using WarehouseWeb.Data.Entities;

namespace WarehouseWeb.Data;

public class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }
    
    public DbSet<UserEntity> Users { get; set; }
}