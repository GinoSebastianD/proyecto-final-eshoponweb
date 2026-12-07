using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.eShopWeb.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.Infrastructure;

public class SecurityHeadersTests
{
    [Fact]
    public async Task AddsSecurityHeadersAndInvokesNextMiddleware()
    {
        using var services = new ServiceCollection().BuildServiceProvider();
        var app = new ApplicationBuilder(services);
        app.UseApplicationSecurityHeaders();
        app.Run(context =>
        {
            context.Response.StatusCode = StatusCodes.Status202Accepted;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();

        await app.Build()(context);

        Assert.Equal("nosniff", context.Response.Headers.XContentTypeOptions.ToString());
        Assert.Equal("DENY", context.Response.Headers.XFrameOptions.ToString());
        Assert.Contains("frame-ancestors 'none'", context.Response.Headers.ContentSecurityPolicy.ToString());
        Assert.Contains("script-src 'self';", context.Response.Headers.ContentSecurityPolicy.ToString());
        Assert.Equal("strict-origin-when-cross-origin", context.Response.Headers["Referrer-Policy"].ToString());
        Assert.Equal(StatusCodes.Status202Accepted, context.Response.StatusCode);
    }

    [Fact]
    public async Task AllowsWebAssemblyOnlyOnAdminAndUsesTheConfiguredApiOrigin()
    {
        using var services = new ServiceCollection().BuildServiceProvider();
        var app = new ApplicationBuilder(services);
        app.UseApplicationSecurityHeaders(new Uri("https://localhost:5099/api/catalog-items"));
        app.Run(_ => Task.CompletedTask);
        var context = new DefaultHttpContext();
        context.Request.Path = "/admin";

        await app.Build()(context);

        var policy = context.Response.Headers.ContentSecurityPolicy.ToString();
        Assert.Contains("'wasm-unsafe-eval'", policy);
        Assert.Contains("connect-src 'self' https://localhost:5099;", policy);
        Assert.DoesNotContain("'unsafe-inline'", policy);
        Assert.DoesNotContain("/api/catalog-items", policy);
    }
}
