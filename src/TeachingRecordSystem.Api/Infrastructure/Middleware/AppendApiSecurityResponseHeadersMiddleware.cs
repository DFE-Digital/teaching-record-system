using Microsoft.Net.Http.Headers;

namespace TeachingRecordSystem.Api.Infrastructure.Middleware;

public class AppendApiSecurityResponseHeadersMiddleware(RequestDelegate next)
{
    private static readonly PathString _swaggerPath = new("/swagger");

    public Task InvokeAsync(HttpContext context)
    {
        // The OpenAPI documents and Swagger UI aren't API responses so are left alone
        if (!context.Request.Path.StartsWithSegments(_swaggerPath))
        {
            var headers = context.Response.Headers;

            // Endpoints that want their responses cached can overwrite this
            headers[HeaderNames.CacheControl] = "no-store";
            headers[HeaderNames.XContentTypeOptions] = "nosniff";
            headers[HeaderNames.ContentSecurityPolicy] = "default-src 'none'; frame-ancestors 'none'";
        }

        return next(context);
    }
}
