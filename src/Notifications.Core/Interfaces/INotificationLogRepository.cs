using Notifications.Core.Models;

namespace Notifications.Core.Interfaces;

public interface INotificationLogRepository
{
    Task AddAsync(NotificationLog log, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NotificationLog>> GetPagedAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
}
