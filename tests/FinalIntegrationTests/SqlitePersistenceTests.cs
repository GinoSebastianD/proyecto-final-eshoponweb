using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace FinalIntegrationTests;

public class SqlitePersistenceTests
{
    [Fact]
    public async Task CatalogSurvivesDisposingAndReopeningDatabaseContext()
    {
        var file = Path.Combine(Path.GetTempPath(), $"eshop-final-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<CatalogContext>().UseSqlite($"Data Source={file};Pooling=False").Options;
        try
        {
            using (var first = new CatalogContext(options))
            {
                await CatalogContextSeed.SeedAsync(first, NullLogger.Instance);
                first.CatalogItems.Add(new CatalogItem(1, 1, "Producto de prueba", "Persistencia", 29.5m, "sample.png"));
                await first.SaveChangesAsync(TestContext.Current.CancellationToken);
            }
            using var second = new CatalogContext(options);
            var item = await second.CatalogItems.SingleAsync(x => x.Name == "Persistencia", TestContext.Current.CancellationToken);
            Assert.Equal(29.5m, item.Price);
            Assert.Equal(13, await second.CatalogItems.CountAsync(TestContext.Current.CancellationToken));
        }
        finally { File.Delete(file); }
    }

    [Fact]
    public async Task IdentitySchemaCanBeCreatedWithSqlite()
    {
        using var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        using var db = new AppIdentityDbContext(new DbContextOptionsBuilder<AppIdentityDbContext>().UseSqlite(connection).Options);
        Assert.True(await db.Database.EnsureCreatedAsync(TestContext.Current.CancellationToken));
        Assert.Empty(await db.Users.ToListAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task IdentitySeedCreatesRolesWithoutDemoUsersWhenDisabled()
    {
        using var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AppIdentityDbContext>(options => options.UseSqlite(connection));
        services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<AppIdentityDbContext>();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>();

        await AppIdentityDbContextSeed.SeedAsync(db,
            scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(),
            scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(), demoPassword: null);

        Assert.Equal(2, await db.Roles.CountAsync(TestContext.Current.CancellationToken));
        Assert.Empty(await db.Users.ToListAsync(TestContext.Current.CancellationToken));
    }
}
