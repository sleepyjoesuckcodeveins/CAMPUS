using CAMPUS.BLL.Models;
using CAMPUS.DOMAIN.Entities;

namespace CAMPUS.BLL.Interfaces;

public interface IDashboardService
{
    /// <summary>Gets the counts per status and the five latest requests that the actor may see.</summary>
    Task<DashboardStats> GetAsync(User actor);
}
