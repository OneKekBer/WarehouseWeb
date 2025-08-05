using WarehouseWeb.Business.Other.Seeding;
using WarehouseWeb.Business.Other.Seeding.Base;

namespace WarehouseWeb.Presentation.BackgroundServices;

public class ApplicationSeeder : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IEnumerable<ISeeder> _seeders;

    public ApplicationSeeder(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _seeders = new List<ISeeder>
        {
            new RolesSeeder(),
            new UsersSeeder()
        };
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        foreach (var seeder in _seeders)
        {
            await seeder.SeedAsync(_serviceProvider, cancellationToken);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
