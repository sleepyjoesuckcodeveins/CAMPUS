using CAMPUS.DOMAIN.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.DAL.Repositories;

// Person 5's part of the request repository. The constructor, _db and InScope are in the base file.
public partial class ServiceRequestRepository
{
    public async Task<List<ChartPoint>> CountByCampusAsync(int? reporterId, int? teamId)
    {
        var points = await InScope(_db.ServiceRequests.AsNoTracking(), reporterId, teamId)
            .GroupBy(r => r.Campus!.Name)
            .Select(g => new ChartPoint { Label = g.Key, Count = g.Count() })
            .ToListAsync();

        return Sort(points);
    }

    public async Task<List<ChartPoint>> CountByCategoryAsync(int? reporterId, int? teamId)
    {
        var points = await InScope(_db.ServiceRequests.AsNoTracking(), reporterId, teamId)
            .GroupBy(r => r.Category!.Name)
            .Select(g => new ChartPoint { Label = g.Key, Count = g.Count() })
            .ToListAsync();

        return Sort(points);
    }

    // Most requests first; equal counts in alphabetical order, so the chart never jumps around.
    private static List<ChartPoint> Sort(List<ChartPoint> points) =>
        points.OrderByDescending(p => p.Count).ThenBy(p => p.Label).ToList();
}
