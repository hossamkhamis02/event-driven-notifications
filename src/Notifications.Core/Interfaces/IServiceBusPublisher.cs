using Notifications.Core.Events;

namespace Notifications.Core.Interfaces;

public interface IServiceBusPublisher
{
    Task PublishAsync<T>(T eventMessage, string correlationId, CancellationToken cancellationToken = default)
        where T : class;
}
