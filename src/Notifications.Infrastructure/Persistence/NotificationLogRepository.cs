using Microsoft.EntityFrameworkCore;
using Notifications.Core.Interfaces;
using Notifications.Core.Models;

namespace Notifications.Infrastructure.Persistence;

public class NotificationLogRepository : INotificationLogRepository
{
    private readonly NotificationDbContext _context;

    public NotificationLogRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(NotificationLog log, CancellationToken cancellationToken = default)
    {
        await _context.NotificationLogs.AddAsync(log, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationLog>> GetPagedAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        return await _context.NotificationLogs
            .OrderByDescending(x => x.SentAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
}
