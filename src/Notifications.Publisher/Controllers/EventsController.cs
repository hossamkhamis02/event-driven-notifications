using Microsoft.AspNetCore.Mvc;
using Notifications.Core.Events;
using Notifications.Core.Interfaces;
using Notifications.Publisher.DTOs;
using Notifications.Publisher.Validators;

namespace Notifications.Publisher.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly IServiceBusPublisher _publisher;
    private readonly INotificationLogRepository _logRepository;
    private readonly ILogger<EventsController> _logger;

    public EventsController(
        IServiceBusPublisher publisher,
        INotificationLogRepository logRepository,
        ILogger<EventsController> logger)
    {
        _publisher = publisher;
        _logRepository = logRepository;
        _logger = logger;
    }

    [HttpPost("order-placed")]
    public async Task<IActionResult> OrderPlaced(OrderPlacedRequest request)
    {
        var validator = new OrderPlacedRequestValidator();
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var correlationId = HttpContext.TraceIdentifier;
        var eventMessage = new OrderPlacedEvent(
            request.OrderId, request.CustomerId, request.CustomerEmail, request.CustomerName,
            request.Items.Select(i => new OrderItem(i.ProductName, i.Quantity, i.Price)).ToList(),
            request.TotalAmount, request.CurrencyCode, request.OrderDate);

        await _publisher.PublishAsync(eventMessage, correlationId);
        return Accepted(new { EventId = Guid.NewGuid() });
    }

    [HttpPost("user-registered")]
    public async Task<IActionResult> UserRegistered(UserRegisteredRequest request)
    {
        var validator = new UserRegisteredRequestValidator();
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var correlationId = HttpContext.TraceIdentifier;
        var eventMessage = new UserRegisteredEvent(
            request.UserId, request.Email, request.FullName, request.RegistrationDate, request.VerificationToken);

        await _publisher.PublishAsync(eventMessage, correlationId);
        return Accepted(new { EventId = Guid.NewGuid() });
    }

    [HttpPost("payment-failed")]
    public async Task<IActionResult> PaymentFailed(PaymentFailedRequest request)
    {
        var validator = new PaymentFailedRequestValidator();
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var correlationId = HttpContext.TraceIdentifier;
        var eventMessage = new PaymentFailedEvent(
            request.OrderId, request.CustomerId, request.CustomerEmail,
            request.FailureReason, request.AttemptedAmount, request.FailedAt);

        await _publisher.PublishAsync(eventMessage, correlationId);
        return Accepted(new { EventId = Guid.NewGuid() });
    }

    [HttpGet("history")]
    public async Task<IActionResult> History(int page = 1, int pageSize = 20)
    {
        var logs = await _logRepository.GetPagedAsync(page, pageSize);
        return Ok(logs);
    }
}
