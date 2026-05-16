using Microsoft.Extensions.Logging;
using Notifications.Core.Interfaces;

namespace Notifications.Infrastructure.Notifications;

public class MockPushSender : IPushSender
{
    private readonly string _outputPath;
    private readonly ILogger<MockPushSender> _logger;

    public MockPushSender(string outputPath, ILogger<MockPushSender> logger)
    {
        _outputPath = outputPath;
        _logger = logger;
    }

    public async Task SendPushAsync(string deviceToken, string title, string body, CancellationToken cancellationToken = default)
    {
        var directory = Path.Combine(_outputPath, "push");
        Directory.CreateDirectory(directory);

        var fileName = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{deviceToken.Substring(0, Math.Min(8, deviceToken.Length))}.txt";
        var filePath = Path.Combine(directory, fileName);

        var content = $"Device: {deviceToken}\nTitle: {title}\nBody: {body}\nSent: {DateTime.UtcNow:O}\n";

        await File.WriteAllTextAsync(filePath, content, cancellationToken);
        _logger.LogInformation("[MOCK PUSH] Saved to {FilePath} | Device: {Device}", filePath, deviceToken);
    }
}
