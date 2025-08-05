namespace WarehouseWeb.Business.Other.Seeding.Base;

public interface ISeeder
{
    public Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken);
}