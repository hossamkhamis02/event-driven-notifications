using MediatR;
using Notifications.Consumer.Workers;
using Notifications.Core.Events;
using Notifications.Core.Interfaces;
using Notifications.Core.Models;

namespace Notifications.Consumer.Handlers;

public class PaymentFailedEmailHandler : INotificationHandler<NotificationEventWrapper>
{
    private readonly IEmailSender _emailSender;
    private readonly INotificationLogRepository _logRepository;
    private readonly ILogger<PaymentFailedEmailHandler> _logger;

    public PaymentFailedEmailHandler(
        IEmailSender emailSender,
        INotificationLogRepository logRepository,
        ILogger<PaymentFailedEmailHandler> logger)
    {
        _emailSender = emailSender;
        _logRepository = logRepository;
        _logger = logger;
    }

    public async Task Handle(NotificationEventWrapper notification, CancellationToken cancellationToken)
    {
        if (notification.Event is not PaymentFailedEvent evt)
            return;

        var subject = $"Payment Failed - Order {evt.OrderId}";
        var retryLink = $"https://example.com/payment/retry?orderId={evt.OrderId}";
        var htmlBody = $@"<html><body>
<h1>Payment Failed</h1>
<p>Hi, we couldn't process your payment for order <strong>{evt.OrderId}</strong>.</p>
<p><strong>Amount:</strong> {evt.AttemptedAmount:C}</p>
<p><strong>Reason:</strong> {evt.FailureReason}</p>
<a href='{retryLink}' style='padding:12px 24px;background:#d13438;color:#fff;text-decoration:none;border-radius:4px;'>Retry Payment</a>
</body></html>";

        await SendAndLogAsync(evt.CustomerEmail, subject, htmlBody, evt, cancellationToken);
    }

    private async Task SendAndLogAsync(string email, string subject, string html, PaymentFailedEvent evt, CancellationToken ct)
    {
        var log = new NotificationLog
        {
            EventId = evt.OrderId,
            EventType = nameof(PaymentFailedEvent),
            RecipientEmail = email,
            Channel = "Email",
            Status = "Pending",
            Payload = System.Text.Json.JsonSerializer.Serialize(evt)
        };

        try
        {
            await _emailSender.SendEmailAsync(email, subject, html, ct);
            log.Status = "Sent";
            log.SentAt = DateTime.UtcNow;
            _logger.LogInformation("Payment failure email sent to {Email} for order {OrderId}", email, evt.OrderId);
        }
        catch (Exception ex)
        {
            log.Status = "Failed";
            log.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Failed to send payment failure email to {Email}", email);
            throw;
        }
        finally
        {
            await _logRepository.AddAsync(log, ct);
        }
    }
}
