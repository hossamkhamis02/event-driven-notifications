using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.Hosting;
using Notifications.Infrastructure.Persistence;

namespace Notifications.Consumer.Workers;

public class DlqMonitorBackgroundService : BackgroundService
{
    private readonly string _connectionString;
    private readonly string _topicName;
    private readonly ILogger<DlqMonitorBackgroundService> _logger;

    public DlqMonitorBackgroundService(
        IConfiguration configuration,
        ILogger<DlqMonitorBackgroundService> logger)
    {
        _connectionString = configuration["ServiceBus:ConnectionString"]!;
        _topicName = configuration["ServiceBus:TopicName"]!;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var subscriptions = new[] { "order-placed", "user-registered", "payment-failed" };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var adminClient = new ServiceBusAdministrationClient(_connectionString);
                foreach (var subscription in subscriptions)
                {
                    try
                    {
                        var props = await adminClient.GetSubscriptionRuntimePropertiesAsync(_topicName, subscription, stoppingToken);
                        var dlqCount = props.Value.DeadLetterMessageCount;
                        if (dlqCount > 0)
                        {
                            _logger.LogWarning("DLQ count for {Subscription}: {Count}", subscription, dlqCount);
                        }
                        else
                        {
                            _logger.LogInformation("DLQ count for {Subscription}: {Count}", subscription, dlqCount);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Could not retrieve DLQ count for {Subscription}", subscription);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DLQ monitoring error");
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}
