using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using WarehouseWeb.Business.Other.Seeding.Base;

namespace WarehouseWeb.Business.Other.Seeding;

public class RolesSeeder : ISeeder
{
    public async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        string[] roles = { "Admin", "User", "Operator", "Manager" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }
    }
}
