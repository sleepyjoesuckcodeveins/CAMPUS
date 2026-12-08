using CAMPUS.BLL.Interfaces;
using CAMPUS.BLL.Models;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;

namespace CAMPUS.BLL.Services;

/// <summary>Builds the homepage numbers and charts: own requests for employees, the team's for support, everything for managers and administrators.</summary>
public class DashboardService : IDashboardService
{
    private const int LatestCount = 5;

    private readonly IServiceRequestRepository _requests;

    public DashboardService(IServiceRequestRepository requests)
    {
        _requests = requests;
    }

    public async Task<DashboardStats> GetAsync(User actor)
    {
        int? reporterId = null;
        int? teamId = null;

        switch (actor.Role)
        {
            case Roles.Employee:
                reporterId = actor.Id;
                break;
            case Roles.SupportTeam:
                if (actor.TeamId is null)
                {
                    return new DashboardStats();
                }
                teamId = actor.TeamId;
                break;
        }

        return new DashboardStats
        {
            Counts = await _requests.CountAsync(reporterId, teamId),
            Latest = await _requests.GetLatestAsync(LatestCount, reporterId, teamId),
            ByCampus = await _requests.CountByCampusAsync(reporterId, teamId),
            ByCategory = await _requests.CountByCategoryAsync(reporterId, teamId)
        };
    }
}
