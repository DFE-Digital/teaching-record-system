using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using TeachingRecordSystem.Core.Services.Webhooks;

namespace TeachingRecordSystem.Api.Endpoints;

public static class WebhookJwks
{
    public static IEndpointConventionBuilder MapWebhookJwks(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapGet("/webhook-jwks", async ctx =>
        {
            var webhookOptions = ctx.RequestServices.GetRequiredService<IOptions<WebhookOptions>>();
            var jsonWebKeySet = webhookOptions.Value.GetJsonWebKeySet();

            // Keys only change on deployment so consumers can cache them for a short time
            ctx.Response.Headers[HeaderNames.CacheControl] = "public, max-age=3600";

            await ctx.Response.WriteAsJsonAsync(jsonWebKeySet);
        });
    }
}
