using MediatR;
using Notifications.Consumer.Workers;
using Notifications.Infrastructure.DependencyInjection;
using Serilog;

namespace Notifications.Consumer;

public class Program
{
    public static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateLogger();

        try
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Logging.ClearProviders();
            builder.Logging.AddSerilog(new LoggerConfiguration()
                .MinimumLevel.Information()
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Service", "Notifications.Consumer")
                .WriteTo.Console()
                .WriteTo.File("./logs/consumer-.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger());

            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());
            builder.Services.AddHostedService<ServiceBusConsumerBackgroundService>();
            builder.Services.AddHostedService<DlqMonitorBackgroundService>();

            var host = builder.Build();
            host.Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Consumer terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
