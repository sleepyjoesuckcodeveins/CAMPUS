using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;
using Microsoft.EntityFrameworkCore;
using CAMPUS.DOMAIN.Enums;

namespace CAMPUS.DAL.Repositories;

// The request repository. This base file holds the constructor and _db for all partial files.
public partial class ServiceRequestRepository : IServiceRequestRepository
{
    private readonly CampusDbContext _db;

    public ServiceRequestRepository(CampusDbContext db)
    {
        _db = db;
    }
    public Task<List<ServiceRequest>> GetLatestAsync(int count, int? reporterId, int? teamId) =>
       InScope(_db.ServiceRequests.AsNoTracking(), reporterId, teamId)
           .Include(r => r.Category)
           .Include(r => r.Campus)
           .Include(r => r.AssignedTeam)
           .OrderByDescending(r => r.CreatedAt)
           .ThenByDescending(r => r.Id)
           .Take(count)
           .ToListAsync();

    public async Task<RequestCounts> CountAsync(int? reporterId, int? teamId)
    {
        var scope = InScope(_db.ServiceRequests.AsNoTracking(), reporterId, teamId);

        return new RequestCounts
        {
            Open = await scope.CountAsync(r => r.Status == RequestStatus.Open),
            InProgress = await scope.CountAsync(r => r.Status == RequestStatus.InProgress),
            Resolved = await scope.CountAsync(r => r.Status == RequestStatus.Resolved),
            Urgent = await scope.CountAsync(r => r.Priority == Priority.Urgent && r.Status != RequestStatus.Resolved)
        };
    }

    // Shared filter for the dashboard: only one reporter's or one team's requests when given.
    private static IQueryable<ServiceRequest> InScope(IQueryable<ServiceRequest> query, int? reporterId, int? teamId)
    {
        if (reporterId.HasValue)
        {
            query = query.Where(r => r.ReporterId == reporterId.Value);
        }

        if (teamId.HasValue)
        {
            query = query.Where(r => r.AssignedTeamId == teamId.Value);
        }

        return query;
    }
}

