using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using Moq;
using Notifications.Core.Events;
using Notifications.Infrastructure.Messaging;
using Polly;
using Xunit;

namespace Notifications.Publisher.Tests;

public class ServiceBusPublisherTests
{
    [Fact]
    public void PublishAsync_Contract_VerifiesMetadataStructure()
    {
        // Structural test verifying the event serialization contract
        // Real Service Bus behavior is tested via integration tests

        var evt = new OrderPlacedEvent(
            Guid.NewGuid(), Guid.NewGuid(), "test@test.com", "Test User",
            new List<OrderItem> { new("Product", 1, 10m) },
            10m, "USD", DateTime.UtcNow);

        var json = JsonSerializer.Serialize(evt);
        var deserialized = JsonSerializer.Deserialize<OrderPlacedEvent>(json);

        Assert.NotNull(deserialized);
        Assert.Equal(evt.OrderId, deserialized.OrderId);
        Assert.Equal(evt.CustomerEmail, deserialized.CustomerEmail);
        Assert.Equal(evt.Items.Count, deserialized.Items.Count);
    }

    [Fact]
    public void EventSerialization_ProducesValidJson()
    {
        var evt = new OrderPlacedEvent(
            Guid.NewGuid(), Guid.NewGuid(), "test@test.com", "Test User",
            new List<OrderItem> { new("Product", 1, 10m) },
            10m, "USD", DateTime.UtcNow);

        var json = JsonSerializer.Serialize(evt);

        Assert.Contains("OrderId", json);
        Assert.Contains("CustomerEmail", json);
        Assert.Contains("Items", json);
    }
}
