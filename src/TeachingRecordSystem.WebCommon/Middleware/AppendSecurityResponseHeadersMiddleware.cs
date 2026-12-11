using Microsoft.AspNetCore.Http;

namespace TeachingRecordSystem.WebCommon.Middleware;

public class AppendSecurityResponseHeadersMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        var response = context.Response;

        response.Headers["X-Frame-Options"] = "SAMEORIGIN";
        response.Headers["X-Xss-Protection"] = "0";
        response.Headers["X-Content-Type-Options"] = "nosniff";
        response.Headers["X-Permitted-Cross-Domain-Policies"] = "none";
        response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        response.Headers["Permissions-Policy"] =
            "accelerometer=(), autoplay=(), bluetooth=(), camera=(), clipboard-read=(), clipboard-write=(self), " +
            "display-capture=(), encrypted-media=(), fullscreen=(self), geolocation=(), gyroscope=(), hid=(), " +
            "magnetometer=(), microphone=(), midi=(), payment=(), picture-in-picture=(), publickey-credentials-get=(), " +
            "screen-wake-lock=(), serial=(), usb=(), xr-spatial-tracking=()";

        return next(context);
    }
}
