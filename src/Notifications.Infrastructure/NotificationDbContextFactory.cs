using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Notifications.Infrastructure.Persistence;

namespace Notifications.Infrastructure;

public class NotificationDbContextFactory : IDesignTimeDbContextFactory<NotificationDbContext>
{
    public NotificationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<NotificationDbContext>();
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=NotificationsDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;");
        return new NotificationDbContext(optionsBuilder.Options);
    }
}
