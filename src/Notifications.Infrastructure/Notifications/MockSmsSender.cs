using Microsoft.Extensions.Logging;
using Notifications.Core.Interfaces;

namespace Notifications.Infrastructure.Notifications;

public class MockSmsSender : ISmsSender
{
    private readonly string _outputPath;
    private readonly ILogger<MockSmsSender> _logger;

    public MockSmsSender(string outputPath, ILogger<MockSmsSender> logger)
    {
        _outputPath = outputPath;
        _logger = logger;
    }

    public async Task SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        var directory = Path.Combine(_outputPath, "sms");
        Directory.CreateDirectory(directory);

        var fileName = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{phoneNumber.Replace("+", "").Replace("-", "")}.txt";
        var filePath = Path.Combine(directory, fileName);

        var content = $"To: {phoneNumber}\nSent: {DateTime.UtcNow:O}\nMessage:\n{message}\n";

        await File.WriteAllTextAsync(filePath, content, cancellationToken);
        _logger.LogInformation("[MOCK SMS] Saved to {FilePath} | To: {PhoneNumber}", filePath, phoneNumber);
    }
}
