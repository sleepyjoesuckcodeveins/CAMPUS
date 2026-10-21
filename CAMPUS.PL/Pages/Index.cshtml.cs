using CAMPUS.BLL.Interfaces;
using CAMPUS.BLL.Models;
using CAMPUS.DOMAIN;
using CAMPUS.PL.Auth;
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
    public string Role { get; private set; } = string.Empty;
    public bool HasNoTeam { get; private set; }
    public DashboardStats Stats { get; private set; } = new();

    public string Subtitle => Role switch
    {
        Roles.Employee => "Here's an overview of your requests.",
        Roles.SupportTeam => "Here's an overview of your team's requests.",
        _ => "Here's an overview of all requests across the campuses."
    };

    public string ListPage => Role switch
    {
        Roles.Employee => "/Requests/Mine",
        Roles.SupportTeam => "/Support/Assigned",
        _ => "/Manager/AllRequests"
    };

    public async Task OnGetAsync()
    {
        IsLoggedIn = _currentUser.IsLoggedIn;
        if (!IsLoggedIn)
        {
            return;
        }

        var actor = await _currentUser.GetUserAsync();
        FirstName = actor.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;
        Role = actor.Role;
        HasNoTeam = actor.Role == Roles.SupportTeam && actor.TeamId is null;
        Stats = await _dashboard.GetAsync(actor);
    }
}
