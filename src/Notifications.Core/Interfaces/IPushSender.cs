namespace Notifications.Core.Interfaces;

public interface IPushSender
{
    Task SendPushAsync(string deviceToken, string title, string body, CancellationToken cancellationToken = default);
}
