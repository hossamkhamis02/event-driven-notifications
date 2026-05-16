using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using Notifications.Core.Interfaces;
using Polly;

namespace Notifications.Infrastructure.Messaging;

public class ServiceBusPublisher : IServiceBusPublisher
{
    private readonly ServiceBusClient _client;
    private readonly ServiceBusSender _sender;
    private readonly ResiliencePipeline _retryPipeline;
    private readonly ILogger<ServiceBusPublisher> _logger;

    public ServiceBusPublisher(
        string connectionString,
        string topicName,
        ResiliencePipeline retryPipeline,
        ILogger<ServiceBusPublisher> logger)
    {
        _client = new ServiceBusClient(connectionString);
        _sender = _client.CreateSender(topicName);
        _retryPipeline = retryPipeline;
        _logger = logger;
    }

    public async Task PublishAsync<T>(T eventMessage, string correlationId, CancellationToken cancellationToken = default)
        where T : class
    {
        var eventId = Guid.NewGuid();
        var eventType = typeof(T).Name;
        var payload = JsonSerializer.Serialize(eventMessage);

        var message = new ServiceBusMessage(payload)
        {
            ApplicationProperties =
            {
                { "EventId", eventId.ToString() },
                { "EventType", eventType },
                { "PublishedAt", DateTime.UtcNow.ToString("O") },
                { "CorrelationId", correlationId }
            }
        };

        await _retryPipeline.ExecuteAsync(async token =>
        {
            _logger.LogInformation("Publishing event {EventType} with ID {EventId}", eventType, eventId);
            await _sender.SendMessageAsync(message, token);
        }, cancellationToken);

        _logger.LogInformation("Event {EventType} published successfully with ID {EventId}", eventType, eventId);
    }
}
