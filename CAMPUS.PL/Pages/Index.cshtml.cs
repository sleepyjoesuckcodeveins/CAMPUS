using CAMPUS.BLL.Interfaces;
using CAMPUS.BLL.Models;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Interface;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CAMPUS.PL.Pages;

public class IndexModel : PageModel
{
    private readonly ICurrentUserService _currentUser;
    private readonly IDashboardService _dashboard;

    public IndexModel(ICurrentUserService currentUser, IDashboardService dashboard)
    {
        _currentUser = currentUser;
        _dashboard = dashboard;
    }

    public bool IsLoggedIn { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public Roles? Role { get; private set; }
    public bool HasNoTeam { get; private set; }
    public DashboardStats Stats { get; private set; } = new();

    public string Subtitle => Role switch
    {
        Roles.Employee => "Here's an overview of your requests.",
        Roles.SupportTeam => "Here's an overview of your team's requests.",
        _ => "Here's an overview of all requests across the campuses."
    };

    // The chart data as JSON, read by wwwroot/js/dashboard-charts.js. Serialize encodes < > & ' so it is safe in an attribute.
    public string StatusLabelsJson => JsonSerializer.Serialize(new[] { "Open", "In progress", "Resolved" });
    public string StatusValuesJson => JsonSerializer.Serialize(new[] { Stats.Counts.Open, Stats.Counts.InProgress, Stats.Counts.Resolved });
    public string CampusLabelsJson => JsonSerializer.Serialize(Stats.ByCampus.Select(p => p.Label));
    public string CampusValuesJson => JsonSerializer.Serialize(Stats.ByCampus.Select(p => p.Count));
    public string CategoryLabelsJson => JsonSerializer.Serialize(Stats.ByCategory.Select(p => p.Label));
    public string CategoryValuesJson => JsonSerializer.Serialize(Stats.ByCategory.Select(p => p.Count));

    // A text version of each chart for screen readers (NFR-08).
    public string CampusSummary => string.Join(", ", Stats.ByCampus.Select(p => $"{p.Label} {p.Count}"));
    public string CategorySummary => string.Join(", ", Stats.ByCategory.Select(p => $"{p.Label} {p.Count}"));

    public string ListPage => Role switch
    {
        Roles.Employee => "/Requests/Mine",
        Roles.SupportTeam => "/Support/Assigned",
        _ => "/Manager/AllRequests"
    };

    public async Task OnGetAsync()
    {
        var actor = await _currentUser.GetUserAsync();
        IsLoggedIn = actor is not null;
        if (actor is null)
        {
            return;
        }

        FirstName = actor.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;
        Role = actor.Role;
        HasNoTeam = actor.Role == Roles.SupportTeam && actor.TeamId is null;
        Stats = await _dashboard.GetAsync(actor);
    }
}
