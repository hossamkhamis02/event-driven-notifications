using MediatR;
using Notifications.Consumer.Workers;
using Notifications.Core.Events;
using Notifications.Core.Interfaces;
using Notifications.Core.Models;

namespace Notifications.Consumer.Handlers;

public class UserRegisteredSmsHandler : INotificationHandler<NotificationEventWrapper>
{
    private readonly ISmsSender _smsSender;
    private readonly INotificationLogRepository _logRepository;
    private readonly ILogger<UserRegisteredSmsHandler> _logger;

    public UserRegisteredSmsHandler(
        ISmsSender smsSender,
        INotificationLogRepository logRepository,
        ILogger<UserRegisteredSmsHandler> logger)
    {
        _smsSender = smsSender;
        _logRepository = logRepository;
        _logger = logger;
    }

    public async Task Handle(NotificationEventWrapper notification, CancellationToken cancellationToken)
    {
        if (notification.Event is not UserRegisteredEvent evt)
            return;

        // Simulated phone lookup - in production this would come from the event or a user service
        var phoneNumber = $"+1-{evt.UserId.ToString()[..8]}";
        var verificationLink = $"https://example.com/verify?token={evt.VerificationToken}";
        var message = $"Welcome {evt.FullName}! Verify your account: {verificationLink}";

        await SendAndLogAsync(phoneNumber, message, evt, cancellationToken);
    }

    private async Task SendAndLogAsync(string phone, string message, UserRegisteredEvent evt, CancellationToken ct)
    {
        var log = new NotificationLog
        {
            EventId = evt.UserId,
            EventType = nameof(UserRegisteredEvent),
            RecipientPhone = phone,
            Channel = "Sms",
            Status = "Pending",
            Payload = System.Text.Json.JsonSerializer.Serialize(evt)
        };

        try
        {
            await _smsSender.SendSmsAsync(phone, message, ct);
            log.Status = "Sent";
            log.SentAt = DateTime.UtcNow;
            _logger.LogInformation("Welcome SMS sent to {Phone} for user {UserId}", phone, evt.UserId);
        }
        catch (Exception ex)
        {
            log.Status = "Failed";
            log.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Failed to send welcome SMS to {Phone}", phone);
            throw;
        }
        finally
        {
            await _logRepository.AddAsync(log, ct);
        }
    }
}
