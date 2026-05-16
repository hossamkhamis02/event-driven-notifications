namespace Notifications.Publisher.DTOs;

public class PaymentFailedRequest
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
    public string FailureReason { get; set; } = string.Empty;
    public decimal AttemptedAmount { get; set; }
    public DateTime FailedAt { get; set; }
}
