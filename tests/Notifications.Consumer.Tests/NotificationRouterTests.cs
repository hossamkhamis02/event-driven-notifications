using Microsoft.Extensions.Logging;
using Moq;
using Notifications.Consumer.Handlers;
using Notifications.Consumer.Workers;
using Notifications.Core.Events;
using Notifications.Core.Interfaces;
using Xunit;

namespace Notifications.Consumer.Tests;

public class NotificationRouterTests
{
    [Fact]
    public async Task OrderPlacedEmailHandler_ReceivesOrderPlacedEvent_SendsEmail()
    {
        var emailMock = new Mock<IEmailSender>();
        var logRepoMock = new Mock<INotificationLogRepository>();
        var loggerMock = new Mock<ILogger<OrderPlacedEmailHandler>>();

        var handler = new OrderPlacedEmailHandler(emailMock.Object, logRepoMock.Object, loggerMock.Object);
        var evt = new OrderPlacedEvent(
            Guid.NewGuid(), Guid.NewGuid(), "customer@test.com", "Customer",
            new List<OrderItem> { new("Book", 1, 15m) }, 15m, "USD", DateTime.UtcNow);

        await handler.Handle(new NotificationEventWrapper(evt), CancellationToken.None);

        emailMock.Verify(x => x.SendEmailAsync(
            "customer@test.com",
            It.Is<string>(s => s.Contains("Order Confirmation")),
            It.Is<string>(s => s.Contains("Book")),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UserRegisteredEvent_RoutesToEmailAndSms()
    {
        var emailMock = new Mock<IEmailSender>();
        var smsMock = new Mock<ISmsSender>();
        var logRepoMock = new Mock<INotificationLogRepository>();
        var emailLoggerMock = new Mock<ILogger<UserRegisteredEmailHandler>>();
        var smsLoggerMock = new Mock<ILogger<UserRegisteredSmsHandler>>();

        var emailHandler = new UserRegisteredEmailHandler(emailMock.Object, logRepoMock.Object, emailLoggerMock.Object);
        var smsHandler = new UserRegisteredSmsHandler(smsMock.Object, logRepoMock.Object, smsLoggerMock.Object);

        var evt = new UserRegisteredEvent(
            Guid.NewGuid(), "user@test.com", "User", DateTime.UtcNow, "token123");

        await emailHandler.Handle(new NotificationEventWrapper(evt), CancellationToken.None);
        await smsHandler.Handle(new NotificationEventWrapper(evt), CancellationToken.None);

        emailMock.Verify(x => x.SendEmailAsync("user@test.com", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        smsMock.Verify(x => x.SendSmsAsync(It.IsAny<string>(), It.Is<string>(s => s.Contains("Welcome")), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PaymentFailedEvent_RoutesToEmailAndSms()
    {
        var emailMock = new Mock<IEmailSender>();
        var smsMock = new Mock<ISmsSender>();
        var logRepoMock = new Mock<INotificationLogRepository>();
        var emailLoggerMock = new Mock<ILogger<PaymentFailedEmailHandler>>();
        var smsLoggerMock = new Mock<ILogger<PaymentFailedSmsHandler>>();

        var emailHandler = new PaymentFailedEmailHandler(emailMock.Object, logRepoMock.Object, emailLoggerMock.Object);
        var smsHandler = new PaymentFailedSmsHandler(smsMock.Object, logRepoMock.Object, smsLoggerMock.Object);

        var evt = new PaymentFailedEvent(
            Guid.NewGuid(), Guid.NewGuid(), "customer@test.com", "Card declined", 99.99m, DateTime.UtcNow);

        await emailHandler.Handle(new NotificationEventWrapper(evt), CancellationToken.None);
        await smsHandler.Handle(new NotificationEventWrapper(evt), CancellationToken.None);

        emailMock.Verify(x => x.SendEmailAsync("customer@test.com", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        smsMock.Verify(x => x.SendSmsAsync(It.IsAny<string>(), It.Is<string>(s => s.Contains("failed")), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task OrderPlacedEvent_DoesNotRouteToSms()
    {
        var smsMock = new Mock<ISmsSender>();
        var logRepoMock = new Mock<INotificationLogRepository>();
        var loggerMock = new Mock<ILogger<UserRegisteredSmsHandler>>();

        var handler = new UserRegisteredSmsHandler(smsMock.Object, logRepoMock.Object, loggerMock.Object);
        var evt = new OrderPlacedEvent(
            Guid.NewGuid(), Guid.NewGuid(), "test@test.com", "Test",
            new List<OrderItem>(), 0, "USD", DateTime.UtcNow);

        await handler.Handle(new NotificationEventWrapper(evt), CancellationToken.None);

        smsMock.Verify(x => x.SendSmsAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
