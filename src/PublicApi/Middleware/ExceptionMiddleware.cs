using System;
using System.Net;
using System.Threading.Tasks;
using BlazorShared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.eShopWeb.ApplicationCore.Exceptions;

namespace Microsoft.eShopWeb.PublicApi.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex) when (!httpContext.Response.HasStarted && !httpContext.RequestAborted.IsCancellationRequested)
        {
            await HandleExceptionAsync(httpContext, ex);        
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var isConflict = exception is DuplicateException or RoleStillAssignedException;
        context.Response.StatusCode = (int)(isConflict ? HttpStatusCode.Conflict : HttpStatusCode.InternalServerError);
        return context.Response.WriteAsJsonAsync(new ErrorDetails
        {
            StatusCode = context.Response.StatusCode,
            Message = isConflict ? exception.Message : "An unexpected error occurred."
        }, context.RequestAborted);
    }
}
