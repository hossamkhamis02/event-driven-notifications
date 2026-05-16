using System.Text.Json;
using Azure.Messaging.ServiceBus;
using MediatR;
using Microsoft.Extensions.Hosting;
using Notifications.Core.Events;
using Notifications.Core.Models;
using Notifications.Infrastructure.Persistence;

namespace Notifications.Consumer.Workers;

public class ServiceBusConsumerBackgroundService : BackgroundService
{
    private readonly string _connectionString;
    private readonly string _topicName;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ServiceBusConsumerBackgroundService> _logger;

    public ServiceBusConsumerBackgroundService(
        IConfiguration configuration,
        IServiceProvider serviceProvider,
        ILogger<ServiceBusConsumerBackgroundService> logger)
    {
        _connectionString = configuration["ServiceBus:ConnectionString"]!;
        _topicName = configuration["ServiceBus:TopicName"]!;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var subscriptions = new[] { "order-placed", "user-registered", "payment-failed" };
        var client = new ServiceBusClient(_connectionString);
        var processors = new List<ServiceBusProcessor>();

        foreach (var subscription in subscriptions)
        {
            var processor = client.CreateProcessor(_topicName, subscription, new ServiceBusProcessorOptions
            {
                MaxConcurrentCalls = 1,
                AutoCompleteMessages = false
            });

            processor.ProcessMessageAsync += async args =>
            {
                using var scope = _serviceProvider.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();

                var correlationId = args.Message.ApplicationProperties.TryGetValue("CorrelationId", out var cid)
                    ? cid?.ToString() : Guid.NewGuid().ToString();
                var eventType = args.Message.ApplicationProperties.TryGetValue("EventType", out var et)
                    ? et?.ToString() : "Unknown";

                using (_logger.BeginScope(new Dictionary<string, object> { { "CorrelationId", correlationId! }, { "EventType", eventType! } }))
                {
                    try
                    {
                        _logger.LogInformation("Processing message on subscription {Subscription}", subscription);

                        var payload = args.Message.Body.ToString();
                        object? eventObj = eventType switch
                        {
                            "OrderPlacedEvent" => JsonSerializer.Deserialize<OrderPlacedEvent>(payload),
                            "UserRegisteredEvent" => JsonSerializer.Deserialize<UserRegisteredEvent>(payload),
                            "PaymentFailedEvent" => JsonSerializer.Deserialize<PaymentFailedEvent>(payload),
                            _ => null
                        };

                        if (eventObj != null)
                        {
                            await mediator.Publish(new NotificationEventWrapper(eventObj), stoppingToken);
                        }

                        await args.CompleteMessageAsync(args.Message, stoppingToken);
                        _logger.LogInformation("Message completed on {Subscription}", subscription);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing message on {Subscription}", subscription);
                        await args.AbandonMessageAsync(args.Message, cancellationToken: stoppingToken);
                    }
                }
            };

            processor.ProcessErrorAsync += args =>
            {
                _logger.LogError(args.Exception, "Service Bus processor error on {Subscription}", subscription);
                return Task.CompletedTask;
            };

            await processor.StartProcessingAsync(stoppingToken);
            processors.Add(processor);
            _logger.LogInformation("Started processor for subscription {Subscription}", subscription);
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }

        foreach (var processor in processors)
        {
            await processor.StopProcessingAsync(stoppingToken);
            await processor.DisposeAsync();
        }

        await client.DisposeAsync();
    }
}

public record NotificationEventWrapper(object Event) : INotification;
