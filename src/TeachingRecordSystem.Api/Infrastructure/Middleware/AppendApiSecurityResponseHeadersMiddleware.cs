using Microsoft.Net.Http.Headers;

namespace TeachingRecordSystem.Api.Infrastructure.Middleware;

public class AppendApiSecurityResponseHeadersMiddleware(RequestDelegate next)
{
    private static readonly PathString _swaggerPath = new("/swagger");

    public Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;
        var isSwaggerRequest = context.Request.Path.StartsWithSegments(_swaggerPath, out var swaggerSubpath);

        // The OpenAPI documents and Swagger UI are public and safe to cache;
        // other endpoints that want their responses cached can overwrite this
        if (!isSwaggerRequest)
        {
            headers[HeaderNames.CacheControl] = "no-store";
        }

        headers[HeaderNames.XContentTypeOptions] = "nosniff";

        // The Swagger UI is an HTML page with scripts and styles so it can't be served with the strict API CSP
        var isSwaggerUiRequest = isSwaggerRequest && !swaggerSubpath.Value!.EndsWith(".json", StringComparison.OrdinalIgnoreCase);

        if (!isSwaggerUiRequest)
        {
            headers[HeaderNames.ContentSecurityPolicy] = "default-src 'none'; frame-ancestors 'none'";
        }

        return next(context);
    }
}
