namespace Notifications.Core.Events;

public record OrderItem(
    string ProductName,
    int Quantity,
    decimal Price
);

public record OrderPlacedEvent(
    Guid OrderId,
    Guid CustomerId,
    string CustomerEmail,
    string CustomerName,
    List<OrderItem> Items,
    decimal TotalAmount,
    string CurrencyCode,
    DateTime OrderDate
);
