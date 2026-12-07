using System;
using Microsoft.AspNetCore.Builder;

namespace Microsoft.eShopWeb.Infrastructure;

public static class SecurityHeaders
{
    public static IApplicationBuilder UseApplicationSecurityHeaders(this IApplicationBuilder app, Uri? api = null)
    {
        return app.Use(async (context, next) =>
        {
            var admin = context.Request.Path.StartsWithSegments("/admin", StringComparison.OrdinalIgnoreCase);
            var script = admin ? "'self' 'wasm-unsafe-eval'" : "'self'";
            var connect = api is null ? "'self'" : $"'self' {api.GetLeftPart(UriPartial.Authority)}";
            context.Response.Headers.ContentSecurityPolicy =
                $"default-src 'self'; script-src {script}; style-src 'self'; connect-src {connect}; " +
                "object-src 'none'; base-uri 'self'; frame-ancestors 'none'; form-action 'self'; " +
                "img-src 'self' data: blob:; font-src 'self' data:; frame-src 'none'";
            context.Response.Headers.XContentTypeOptions = "nosniff";
            context.Response.Headers.XFrameOptions = "DENY";
            context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            await next(context);
        });
    }
}
