using System.Security.Cryptography;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.Infrastructure;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;
using Roles = BlazorShared.Authorization.Constants.Roles;

namespace FinalIntegrationTests;

public class StoreSeedTests
{
    [Fact]
    public async Task SeedsExpectedRolesAndRotatesTheDemoPasswordsWithoutCreatingDuplicates()
    {
        var initialPassword = NewPassword();
        var rotatedPassword = NewPassword();
        await using var catalog = await OpenDatabase();
        await using var identity = await OpenDatabase();
        await using var app = BuildStore(catalog, identity, Environments.Development, demoPassword: initialPassword);

        await app.SeedDatabaseAsync();
        await app.SeedDatabaseAsync();
        await using var scope = app.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        Assert.Equal(3, await users.Users.CountAsync(TestContext.Current.CancellationToken));
        var administrator = Assert.IsType<ApplicationUser>(await users.FindByNameAsync("admin@microsoft.com"));
        var productManager = Assert.IsType<ApplicationUser>(await users.FindByNameAsync("productmgr@microsoft.com"));
        var buyer = Assert.IsType<ApplicationUser>(await users.FindByNameAsync("demouser@microsoft.com"));
        Assert.True(await users.IsInRoleAsync(administrator, Roles.ADMINISTRATORS));
        Assert.True(await users.IsInRoleAsync(productManager, Roles.PRODUCT_MANAGERS));
        Assert.Empty(await users.GetRolesAsync(buyer));
        Assert.True(await users.CheckPasswordAsync(administrator, initialPassword));

        app.Configuration["DemoAccounts:InitialPassword"] = rotatedPassword;
        await app.SeedDatabaseAsync();

        await using var verificationScope = app.Services.CreateAsyncScope();
        var freshUsers = verificationScope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var rotatedUser = Assert.IsType<ApplicationUser>(await freshUsers.FindByIdAsync(administrator.Id));
        Assert.True(await freshUsers.CheckPasswordAsync(rotatedUser, rotatedPassword));
        Assert.False(await freshUsers.CheckPasswordAsync(rotatedUser, initialPassword));
    }

    [Theory]
    [InlineData("Production", "Demo accounts are only available")]
    [InlineData("Development", "InitialPassword is required")]
    public async Task RefusesUnsafeDemoAccountConfiguration(string environment, string expectedError)
    {
        await using var catalog = await OpenDatabase();
        await using var identity = await OpenDatabase();
        await using var app = BuildStore(catalog, identity, environment);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => app.SeedDatabaseAsync());
        Assert.Contains(expectedError, error.Message);
    }

    [Fact]
    public async Task RejectsAConfiguredPasswordThatDoesNotMeetIdentityPolicy()
    {
        await using var catalog = await OpenDatabase();
        await using var identity = await OpenDatabase();
        await using var app = BuildStore(catalog, identity, Environments.Development, demoPassword: "a");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => app.SeedDatabaseAsync());
        Assert.Contains("PasswordTooShort", error.Message);
    }

    private static WebApplication BuildStore(SqliteConnection catalog, SqliteConnection identity, string environment,
        string? demoPassword = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = environment });
        builder.Configuration["SeedDemoUsers"] = "true";
        builder.Configuration["DemoAccounts:InitialPassword"] = demoPassword;
        builder.Services.AddDataProtection();
        builder.Services.AddDbContext<CatalogContext>(options => options.UseSqlite(catalog));
        builder.Services.AddDbContext<AppIdentityDbContext>(options => options.UseSqlite(identity));
        builder.Services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppIdentityDbContext>().AddDefaultTokenProviders();
        return builder.Build();
    }

    private static async Task<SqliteConnection> OpenDatabase()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        return connection;
    }

    private static string NewPassword() => "Qa1!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(18));
}
