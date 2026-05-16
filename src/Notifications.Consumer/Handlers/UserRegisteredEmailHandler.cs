using MediatR;
using Notifications.Consumer.Workers;
using Notifications.Core.Events;
using Notifications.Core.Interfaces;
using Notifications.Core.Models;

namespace Notifications.Consumer.Handlers;

public class UserRegisteredEmailHandler : INotificationHandler<NotificationEventWrapper>
{
    private readonly IEmailSender _emailSender;
    private readonly INotificationLogRepository _logRepository;
    private readonly ILogger<UserRegisteredEmailHandler> _logger;

    public UserRegisteredEmailHandler(
        IEmailSender emailSender,
        INotificationLogRepository logRepository,
        ILogger<UserRegisteredEmailHandler> logger)
    {
        _emailSender = emailSender;
        _logRepository = logRepository;
        _logger = logger;
    }

    public async Task Handle(NotificationEventWrapper notification, CancellationToken cancellationToken)
    {
        if (notification.Event is not UserRegisteredEvent evt)
            return;

        var subject = "Welcome! Verify your account";
        var verificationLink = $"https://example.com/verify?token={evt.VerificationToken}";
        var htmlBody = $@"<html><body>
<h1>Welcome, {evt.FullName}!</h1>
<p>Thanks for registering. Please verify your account:</p>
<a href='{verificationLink}' style='padding:12px 24px;background:#0078d4;color:#fff;text-decoration:none;border-radius:4px;'>Verify Account</a>
<p>Link: {verificationLink}</p>
</body></html>";

        await SendAndLogAsync(evt.Email, subject, htmlBody, evt, cancellationToken);
    }

    private async Task SendAndLogAsync(string email, string subject, string html, UserRegisteredEvent evt, CancellationToken ct)
    {
        var log = new NotificationLog
        {
            EventId = evt.UserId,
            EventType = nameof(UserRegisteredEvent),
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
            _logger.LogInformation("Welcome email sent to {Email} for user {UserId}", email, evt.UserId);
        }
        catch (Exception ex)
        {
            log.Status = "Failed";
            log.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Failed to send welcome email to {Email}", email);
            throw;
        }
        finally
        {
            await _logRepository.AddAsync(log, ct);
        }
    }
}
