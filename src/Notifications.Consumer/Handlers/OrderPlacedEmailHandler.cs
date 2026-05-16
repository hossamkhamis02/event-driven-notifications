using MediatR;
using Notifications.Consumer.Workers;
using Notifications.Core.Events;
using Notifications.Core.Interfaces;
using Notifications.Core.Models;

namespace Notifications.Consumer.Handlers;

public class OrderPlacedEmailHandler : INotificationHandler<NotificationEventWrapper>
{
    private readonly IEmailSender _emailSender;
    private readonly INotificationLogRepository _logRepository;
    private readonly ILogger<OrderPlacedEmailHandler> _logger;

    public OrderPlacedEmailHandler(
        IEmailSender emailSender,
        INotificationLogRepository logRepository,
        ILogger<OrderPlacedEmailHandler> logger)
    {
        _emailSender = emailSender;
        _logRepository = logRepository;
        _logger = logger;
    }

    public async Task Handle(NotificationEventWrapper notification, CancellationToken cancellationToken)
    {
        if (notification.Event is not OrderPlacedEvent evt)
            return;

        var subject = $"Order Confirmation - {evt.OrderId}";
        var htmlBody = $@"<html><body>
<h1>Thank you for your order, {evt.CustomerName}!</h1>
<p>Order ID: {evt.OrderId}</p>
<p>Date: {evt.OrderDate:yyyy-MM-dd HH:mm}</p>
<table border='1' cellpadding='8'><tr><th>Product</th><th>Qty</th><th>Price</th></tr>
{string.Join("", evt.Items.Select(i => $"<tr><td>{i.ProductName}</td><td>{i.Quantity}</td><td>{i.Price:C}</td></tr>"))}
</table>
<p><strong>Total: {evt.TotalAmount:C} {evt.CurrencyCode}</strong></p>
</body></html>";

        await SendAndLogAsync(evt.CustomerEmail, subject, htmlBody, evt, cancellationToken);
    }

    private async Task SendAndLogAsync(string email, string subject, string html, OrderPlacedEvent evt, CancellationToken ct)
    {
        var log = new NotificationLog
        {
            EventId = evt.OrderId,
            EventType = nameof(OrderPlacedEvent),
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
            _logger.LogInformation("Order confirmation email sent to {Email} for order {OrderId}", email, evt.OrderId);
        }
        catch (Exception ex)
        {
            log.Status = "Failed";
            log.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Failed to send order confirmation email to {Email}", email);
            throw;
        }
        finally
        {
            await _logRepository.AddAsync(log, ct);
        }
    }
}
