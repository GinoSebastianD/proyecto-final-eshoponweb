using Microsoft.AspNetCore.Builder;

namespace Microsoft.eShopWeb.Infrastructure;

public static class SecurityHeaders
{
    public static IApplicationBuilder UseApplicationSecurityHeaders(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            context.Response.Headers.XContentTypeOptions = "nosniff";
            context.Response.Headers.XFrameOptions = "SAMEORIGIN";
            context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            await next(context);
        });
    }
}
