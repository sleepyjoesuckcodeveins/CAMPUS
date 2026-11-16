namespace CAMPUS.DOMAIN.Repositories;

// Person 5's part of the request repository: the numbers for the dashboard charts.
public partial interface IServiceRequestRepository
{
    // Number of requests per campus, most first. Only one reporter's or one team's requests when given.
    Task<List<ChartPoint>> CountByCampusAsync(int? reporterId, int? teamId);

    // Number of requests per category, most first. Only one reporter's or one team's requests when given.
    Task<List<ChartPoint>> CountByCategoryAsync(int? reporterId, int? teamId);
}
