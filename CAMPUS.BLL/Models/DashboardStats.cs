using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;

namespace CAMPUS.BLL.Models;

/// The numbers and the latest requests on the homepage.
public class DashboardStats
{
    public RequestCounts Counts { get; set; } = new();

    /// At most 5 requests, newest first.
    public List<ServiceRequest> Latest { get; set; } = [];

    /// Requests per campus, most first, for the campus chart.
    public List<ChartPoint> ByCampus { get; set; } = [];

    /// Requests per category, most first, for the category chart.
    public List<ChartPoint> ByCategory { get; set; } = [];
}