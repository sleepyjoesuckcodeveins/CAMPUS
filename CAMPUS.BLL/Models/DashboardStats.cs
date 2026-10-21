using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;

namespace CAMPUS.BLL.Models;

/// <summary>The numbers and latest requests shown on the homepage.</summary>
public class DashboardStats
{
    public RequestCounts Counts { get; set; } = new();
    public List<ServiceRequest> Latest { get; set; } = new();
}
