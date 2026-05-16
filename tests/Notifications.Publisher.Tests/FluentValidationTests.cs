using Notifications.Publisher.DTOs;
using Notifications.Publisher.Validators;
using Xunit;

namespace Notifications.Publisher.Tests;

public class FluentValidationTests
{
    [Fact]
    public void OrderPlacedRequestValidator_InvalidEmail_ReturnsError()
    {
        var validator = new OrderPlacedRequestValidator();
        var request = new OrderPlacedRequest
        {
            CustomerEmail = "invalid-email",
            CustomerName = "Test",
            Items = new List<OrderItemRequest> { new() { ProductName = "A", Quantity = 1, Price = 1 } }
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "CustomerEmail");
    }

    [Fact]
    public void OrderPlacedRequestValidator_ValidRequest_Passes()
    {
        var validator = new OrderPlacedRequestValidator();
        var request = new OrderPlacedRequest
        {
            OrderId = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            CustomerEmail = "test@example.com",
            CustomerName = "Test User",
            Items = new List<OrderItemRequest> { new() { ProductName = "Widget", Quantity = 2, Price = 9.99m } },
            TotalAmount = 19.98m,
            CurrencyCode = "USD",
            OrderDate = DateTime.UtcNow
        };

        var result = validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void UserRegisteredRequestValidator_MissingVerificationToken_Fails()
    {
        var validator = new UserRegisteredRequestValidator();
        var request = new UserRegisteredRequest
        {
            Email = "test@example.com",
            FullName = "Test"
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "VerificationToken");
    }

    [Fact]
    public void PaymentFailedRequestValidator_NegativeAmount_Fails()
    {
        var validator = new PaymentFailedRequestValidator();
        var request = new PaymentFailedRequest
        {
            OrderId = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            CustomerEmail = "test@example.com",
            FailureReason = "Card declined",
            AttemptedAmount = -5
        };

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "AttemptedAmount");
    }
}
