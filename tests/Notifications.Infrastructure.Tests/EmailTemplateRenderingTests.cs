using Notifications.Core.Events;
using Xunit;

namespace Notifications.Infrastructure.Tests;

public class EmailTemplateRenderingTests
{
    [Fact]
    public void OrderPlacedEvent_ContainsRequiredFields()
    {
        var evt = new OrderPlacedEvent(
            Guid.NewGuid(), Guid.NewGuid(), "test@test.com", "Customer",
            new List<OrderItem> { new("Widget", 2, 5.99m), new("Gadget", 1, 12.50m) },
            24.48m, "USD", DateTime.UtcNow);

        Assert.NotEmpty(evt.Items);
        Assert.True(evt.TotalAmount > 0);
        Assert.NotNull(evt.CustomerEmail);
    }

    [Fact]
    public void UserRegisteredEvent_HasVerificationToken()
    {
        var evt = new UserRegisteredEvent(
            Guid.NewGuid(), "user@test.com", "User", DateTime.UtcNow, "verify-token-123");

        Assert.False(string.IsNullOrWhiteSpace(evt.VerificationToken));
    }

    [Fact]
    public void PaymentFailedEvent_HasFailureReason()
    {
        var evt = new PaymentFailedEvent(
            Guid.NewGuid(), Guid.NewGuid(), "test@test.com", "Insufficient funds", 49.99m, DateTime.UtcNow);

        Assert.False(string.IsNullOrWhiteSpace(evt.FailureReason));
        Assert.True(evt.AttemptedAmount > 0);
    }
}
