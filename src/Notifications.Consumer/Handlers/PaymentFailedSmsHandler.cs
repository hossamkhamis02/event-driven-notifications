using MediatR;
using Notifications.Consumer.Workers;
using Notifications.Core.Events;
using Notifications.Core.Interfaces;
using Notifications.Core.Models;

namespace Notifications.Consumer.Handlers;

public class PaymentFailedSmsHandler : INotificationHandler<NotificationEventWrapper>
{
    private readonly ISmsSender _smsSender;
    private readonly INotificationLogRepository _logRepository;
    private readonly ILogger<PaymentFailedSmsHandler> _logger;

    public PaymentFailedSmsHandler(
        ISmsSender smsSender,
        INotificationLogRepository logRepository,
        ILogger<PaymentFailedSmsHandler> logger)
    {
        _smsSender = smsSender;
        _logRepository = logRepository;
        _logger = logger;
    }

    public async Task Handle(NotificationEventWrapper notification, CancellationToken cancellationToken)
    {
        if (notification.Event is not PaymentFailedEvent evt)
            return;

        var phoneNumber = $"+1-{evt.CustomerId.ToString()[..8]}";
        var message = $"Payment of {evt.AttemptedAmount:C} failed. Please update your payment method.";

        await SendAndLogAsync(phoneNumber, message, evt, cancellationToken);
    }

    private async Task SendAndLogAsync(string phone, string message, PaymentFailedEvent evt, CancellationToken ct)
    {
        var log = new NotificationLog
        {
            EventId = evt.OrderId,
            EventType = nameof(PaymentFailedEvent),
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
            _logger.LogInformation("Payment failure SMS sent to {Phone} for order {OrderId}", phone, evt.OrderId);
        }
        catch (Exception ex)
        {
            log.Status = "Failed";
            log.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Failed to send payment failure SMS to {Phone}", phone);
            throw;
        }
        finally
        {
            await _logRepository.AddAsync(log, ct);
        }
    }
}
