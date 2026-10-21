using CAMPUS.DOMAIN.Entities;

namespace CAMPUS.DOMAIN.Repositories;

public interface INotificationLogRepository
{
    /// <summary>Adds a log row for one sent (or failed) e-mail and saves it.</summary>
    Task AddAsync(NotificationLog log);
}
