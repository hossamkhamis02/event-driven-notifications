namespace Notifications.Core.Models;

public class NotificationLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? RecipientEmail { get; set; }
    public string? RecipientPhone { get; set; }
    public string Channel { get; set; } = string.Empty; // Email, Sms, Push
    public string Status { get; set; } = string.Empty; // Sent, Failed
    public DateTime? SentAt { get; set; }
    public string? ErrorMessage { get; set; }
    public string Payload { get; set; } = string.Empty;
}
