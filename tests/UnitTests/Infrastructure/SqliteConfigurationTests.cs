using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.Infrastructure;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.Infrastructure;

public class SqliteConfigurationTests
{
    [Theory]
    [InlineData(typeof(CatalogItem), "catalog_hilo")]
    [InlineData(typeof(CatalogBrand), "catalog_brand_hilo")]
    [InlineData(typeof(CatalogType), "catalog_type_hilo")]
    public void SqlServerRetainsItsExistingIdentitySequences(Type entity, string sequence)
    {
        var options = new DbContextOptionsBuilder<CatalogContext>()
            .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ModelOnly;Trusted_Connection=True;").Options;
        using var context = new CatalogContext(options);
        var property = context.Model.FindEntityType(entity)?.FindProperty("Id");
        Assert.NotNull(property);
        Assert.Equal(sequence, property.GetHiLoSequenceName());
    }

    [Theory]
    [InlineData("Catalog")]
    [InlineData("Identity")]
    public void SelectsSqliteForBothDatabaseContexts(string context)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DatabaseProvider"] = "Sqlite",
            ["ConnectionStrings:CatalogConnection"] = "Data Source=:memory:",
            ["ConnectionStrings:IdentityConnection"] = "Data Source=:memory:"
        }).Build();
        var services = new ServiceCollection();
        services.ConfigureLocalDatabaseContexts(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var database = context == "Catalog"
            ? scope.ServiceProvider.GetRequiredService<CatalogContext>().Database
            : scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>().Database;
        Assert.True(database.IsSqlite());
    }
}
