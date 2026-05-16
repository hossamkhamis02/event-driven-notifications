using Microsoft.Extensions.Logging;
using Notifications.Core.Interfaces;

namespace Notifications.Infrastructure.Notifications;

public class TwilioSmsSender : ISmsSender
{
    private readonly string _accountSid;
    private readonly string _authToken;
    private readonly string _fromNumber;
    private readonly ILogger<TwilioSmsSender> _logger;

    public TwilioSmsSender(
        string accountSid, string authToken, string fromNumber,
        ILogger<TwilioSmsSender> logger)
    {
        _accountSid = accountSid;
        _authToken = authToken;
        _fromNumber = fromNumber;
        _logger = logger;
    }

    public async Task SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending SMS via Twilio to {PhoneNumber}", phoneNumber);
        // In production: var messageResource = await MessageResource.CreateAsync(...)
        await Task.CompletedTask;
    }
}
