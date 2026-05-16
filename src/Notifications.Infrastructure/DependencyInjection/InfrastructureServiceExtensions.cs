using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Notifications.Core.Interfaces;
using Notifications.Infrastructure.Messaging;
using Notifications.Infrastructure.Notifications;
using Notifications.Infrastructure.Persistence;
using Polly;
using Polly.Retry;

namespace Notifications.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<NotificationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<INotificationLogRepository, NotificationLogRepository>();

        // Polly resilience pipelines
        var serviceBusRetry = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(1),
                BackoffType = DelayBackoffType.Exponential,
                OnRetry = args =>
                {
                    Console.WriteLine($"Retry {args.AttemptNumber} after {args.RetryDelay}");
                    return ValueTask.CompletedTask;
                }
            })
            .Build();

        var dispatchRetry = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 2,
                Delay = TimeSpan.FromSeconds(1),
                BackoffType = DelayBackoffType.Constant,
                OnRetry = args =>
                {
                    Console.WriteLine($"Dispatch retry {args.AttemptNumber}");
                    return ValueTask.CompletedTask;
                }
            })
            .Build();

        services.AddSingleton(serviceBusRetry);
        services.AddSingleton(dispatchRetry);

        // Service Bus Publisher
        var serviceBusConnection = configuration["ServiceBus:ConnectionString"]!;
        var topicName = configuration["ServiceBus:TopicName"]!;
        services.AddSingleton<IServiceBusPublisher>(sp =>
        {
            var retryPipeline = sp.GetRequiredService<ResiliencePipeline>();
            var logger = sp.GetRequiredService<ILogger<ServiceBusPublisher>>();
            return new ServiceBusPublisher(serviceBusConnection, topicName, retryPipeline, logger);
        });

        // Notification Senders (mock or real based on config)
        var outputPath = configuration["MockOutputPath"] ?? "./output";
        var useMockEmail = configuration.GetValue<bool>("UseMockEmail", true);
        var useMockSms = configuration.GetValue<bool>("UseMockSms", true);

        if (useMockEmail)
        {
            services.AddSingleton<IEmailSender>(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<MockEmailSender>>();
                return new MockEmailSender(outputPath, logger);
            });
        }
        else
        {
            services.AddSingleton<IEmailSender>(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<SmtpEmailSender>>();
                return new SmtpEmailSender(
                    configuration["Smtp:Host"]!,
                    configuration.GetValue<int>("Smtp:Port", 587),
                    configuration["Smtp:Username"]!,
                    configuration["Smtp:Password"]!,
                    configuration["Smtp:FromAddress"]!,
                    logger);
            });
        }

        if (useMockSms)
        {
            services.AddSingleton<ISmsSender>(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<MockSmsSender>>();
                return new MockSmsSender(outputPath, logger);
            });
        }
        else
        {
            services.AddSingleton<ISmsSender>(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<TwilioSmsSender>>();
                return new TwilioSmsSender(
                    configuration["Twilio:AccountSid"]!,
                    configuration["Twilio:AuthToken"]!,
                    configuration["Twilio:FromNumber"]!,
                    logger);
            });
        }

        services.AddSingleton<IPushSender>(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<MockPushSender>>();
            return new MockPushSender(outputPath, logger);
        });

        return services;
    }
}
