namespace Notifications.Core.Events;

public record PaymentFailedEvent(
    Guid OrderId,
    Guid CustomerId,
    string CustomerEmail,
    string FailureReason,
    decimal AttemptedAmount,
    DateTime FailedAt
);
