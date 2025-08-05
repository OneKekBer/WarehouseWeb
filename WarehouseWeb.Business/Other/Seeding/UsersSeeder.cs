using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using WarehouseWeb.Business.Other.Seeding.Base;
using WarehouseWeb.Data.Models.Entities;

namespace WarehouseWeb.Business.Other.Seeding;

public class UsersSeeder : ISeeder
{
    public async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UserEntity>>();

        const string adminEmail = "admin@admin.com";
        const string adminPassword = "admin123";

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin is not null) return;

        var adminUser = new UserEntity
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (!result.Succeeded)
            throw new Exception(string.Join('\n', result.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}
