using Microsoft.Extensions.Logging;
using Notifications.Core.Interfaces;

namespace Notifications.Infrastructure.Notifications;

public class MockEmailSender : IEmailSender
{
    private readonly string _outputPath;
    private readonly ILogger<MockEmailSender> _logger;

    public MockEmailSender(string outputPath, ILogger<MockEmailSender> logger)
    {
        _outputPath = outputPath;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        var directory = Path.Combine(_outputPath, "emails");
        Directory.CreateDirectory(directory);

        var fileName = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{to.Replace("@", "_")}_{subject.Replace(" ", "_")}.html";
        var filePath = Path.Combine(directory, fileName);

        var content = $@"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"" /><title>{subject}</title></head>
<body>
<h1>To: {to}</h1>
<h2>Subject: {subject}</h2>
<hr />
{htmlBody}
</body>
</html>";

        await File.WriteAllTextAsync(filePath, content, cancellationToken);
        _logger.LogInformation("[MOCK EMAIL] Saved to {FilePath} | To: {To} | Subject: {Subject}", filePath, to, subject);
    }
}
