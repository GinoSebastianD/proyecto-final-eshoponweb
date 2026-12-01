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
        Assert.Equal("SAMEORIGIN", context.Response.Headers.XFrameOptions.ToString());
        Assert.Equal("strict-origin-when-cross-origin", context.Response.Headers["Referrer-Policy"].ToString());
        Assert.Equal(StatusCodes.Status202Accepted, context.Response.StatusCode);
    }
}
