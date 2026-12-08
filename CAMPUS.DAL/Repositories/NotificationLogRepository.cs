using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;

namespace CAMPUS.DAL.Repositories;

/// <summary>Saves a row for every e-mail that CAMPUS tries to send.</summary>
public class NotificationLogRepository : INotificationLogRepository
{
    private readonly CampusDbContext _db;

    public NotificationLogRepository(CampusDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(NotificationLog log)
    {
        _db.NotificationLogs.Add(log);
        await _db.SaveChangesAsync();
    }
}
