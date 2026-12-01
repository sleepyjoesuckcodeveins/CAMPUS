using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.DAL.Repositories;

public class RequestEditRepository : IRequestEditRepository
{
    private readonly CampusDbContext _db;

    public RequestEditRepository(CampusDbContext db)
    {
        _db = db;
    }

    public async Task<RequestEdit?> GetByIdAsync(int id)
    {
        return await WithDetails(_db.RequestEdits)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<bool> HasPendingAsync(int requestId)
    {
        return await _db.RequestEdits
            .AnyAsync(e => e.ServiceRequestId == requestId && e.Status == EditStatus.Pending);
    }

    public async Task<List<RequestEdit>> GetPendingAsync()
    {
        return await WithDetails(_db.RequestEdits.AsNoTracking())
            .Where(e => e.Status == EditStatus.Pending)
            .OrderBy(e => e.ProposedAt)
            .ThenBy(e => e.Id)
            .ToListAsync();
    }

    public async Task AddAsync(RequestEdit edit)
    {
        _db.RequestEdits.Add(edit);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(RequestEdit edit)
    {
        // An edit from GetByIdAsync is already tracked; only attach it when it isn't.
        if (_db.Entry(edit).State == EntityState.Detached)
            _db.RequestEdits.Update(edit);

        await _db.SaveChangesAsync();
    }

    // The related data the approvals page and the service need.
    private static IQueryable<RequestEdit> WithDetails(IQueryable<RequestEdit> query)
    {
        return query
            .Include(e => e.ServiceRequest).ThenInclude(r => r!.Category)
            .Include(e => e.ServiceRequest).ThenInclude(r => r!.Campus)
            .Include(e => e.ServiceRequest).ThenInclude(r => r!.Reporter)
            .Include(e => e.ServiceRequest).ThenInclude(r => r!.AssignedTeam)
            .Include(e => e.Category)
            .Include(e => e.Campus)
            .Include(e => e.ProposedBy);
    }
}
