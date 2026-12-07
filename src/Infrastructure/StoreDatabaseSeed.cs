using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.eShopWeb.Infrastructure;

public static class StoreDatabaseSeed
{
    public static async Task SeedDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        await CatalogContextSeed.SeedAsync(services.GetRequiredService<CatalogContext>(), app.Logger);

        string? demoPassword = null;
        if (app.Configuration.GetValue<bool>("SeedDemoUsers"))
        {
            if (!app.Environment.IsLocalDevelopment())
                throw new System.InvalidOperationException("Demo accounts are only available in a local environment.");

            demoPassword = app.Configuration["DemoAccounts:InitialPassword"];
            if (string.IsNullOrWhiteSpace(demoPassword))
                throw new System.InvalidOperationException("DemoAccounts:InitialPassword is required to seed demo accounts.");
        }

        await AppIdentityDbContextSeed.SeedAsync(
            services.GetRequiredService<AppIdentityDbContext>(),
            services.GetRequiredService<UserManager<ApplicationUser>>(),
            services.GetRequiredService<RoleManager<IdentityRole>>(), demoPassword);
    }
}
