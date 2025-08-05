// Correct RoleStore implementation

using Microsoft.AspNetCore.Identity;
using WarehouseWeb.Data;
using WarehouseWeb.Data.Models.Entities;

namespace WarehouseWeb.Presentation.Other.Extensions;

public static class IdentityExtensions
{
    public static void AddIdentity(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminAccess", 
                policy => policy.RequireRole("Admin"));
            
            options.AddPolicy("ManagerAccess", 
                policy => policy.RequireRole("Admin", "Manager"));

            options.AddPolicy("OperatorAccess",
                policy => policy.RequireRole("Admin", "Manager", "Operator"));
        });
        
        //config authentication
        /*services.AddAuthentication()
            .AddCookie(IdentityConstants.ApplicationScheme)
            .AddBearerToken(IdentityConstants.BearerScheme);
            */

        services.AddIdentity<UserEntity, IdentityRole<Guid>>(options =>
            {
                //password options))
                options.Password.RequireDigit = false;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                
                //user options
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<DatabaseContext>()
            .AddDefaultTokenProviders()
            .AddApiEndpoints();
    }
}