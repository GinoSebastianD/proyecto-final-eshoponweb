using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Roles = BlazorShared.Authorization.Constants.Roles;

namespace Microsoft.eShopWeb.Infrastructure.Identity;

public static class AppIdentityDbContextSeed
{
    public static async Task SeedAsync(
        AppIdentityDbContext database, UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles,
        string? demoPassword)
    {
        if (database.Database.IsSqlServer())
            await database.Database.MigrateAsync();
        else if (database.Database.IsSqlite())
            await database.Database.EnsureCreatedAsync();

        foreach (var role in new[] { Roles.ADMINISTRATORS, Roles.PRODUCT_MANAGERS })
        {
            if (!await roles.RoleExistsAsync(role))
                EnsureSucceeded(await roles.CreateAsync(new IdentityRole(role)));
        }

        if (demoPassword is null)
            return;

        await SeedUserAsync(users, "demouser@microsoft.com", demoPassword);
        await SeedUserAsync(users, "productmgr@microsoft.com", demoPassword, Roles.PRODUCT_MANAGERS);
        await SeedUserAsync(users, "admin@microsoft.com", demoPassword, Roles.ADMINISTRATORS);
    }

    private static async Task SeedUserAsync(UserManager<ApplicationUser> users, string username, string password, string? role = null)
    {
        var user = await users.FindByNameAsync(username);
        if (user is null)
        {
            user = new ApplicationUser { UserName = username, Email = username };
            EnsureSucceeded(await users.CreateAsync(user, password));
        }
        else if (!await users.CheckPasswordAsync(user, password))
        {
            var resetToken = await users.GeneratePasswordResetTokenAsync(user);
            EnsureSucceeded(await users.ResetPasswordAsync(user, resetToken, password));
        }

        if (role is not null && !await users.IsInRoleAsync(user, role))
            EnsureSucceeded(await users.AddToRoleAsync(user, role));
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException("Cannot provision demo identity: " + string.Join(", ", result.Errors.Select(error => error.Code)));
    }
}
