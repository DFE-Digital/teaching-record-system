using Hangfire;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Sentry.Hangfire;
using Serilog;

namespace TeachingRecordSystem.Worker.Infrastructure.Logging;

public static class HostApplicationBuilderExtensions
{
    public static HostApplicationBuilder ConfigureLogging(this HostApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();

        if (builder.Environment.IsProduction())
        {
            SentrySdk.Init(options =>
            {
                options.Dsn = builder.Configuration.GetRequiredValue("Sentry:Dsn");
                options.IsGlobalModeEnabled = true;
                options.AddExceptionFilterForType<OperationCanceledException>();
            });

            GlobalConfiguration.Configuration.UseSentry();
        }

        builder.Services.AddSerilog((services, config) => config.ConfigureSerilog(builder.Environment, builder.Configuration, services));

        return builder;
    }
}
