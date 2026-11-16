using CAMPUS.BLL.Interfaces;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Interface;
using CAMPUS.DOMAIN.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CAMPUS.PL.Pages.Admin;

[Authorize(Roles = nameof(Roles.Administrator))]
public class TeamsModel : PageModel
{
    private readonly ITeamService _teams;
    private readonly IUserService _users;
    private readonly ICurrentUserService _currentUser;

    public TeamsModel(ITeamService teams, IUserService users, ICurrentUserService currentUser)
    {
        _teams = teams;
        _users = users;
        _currentUser = currentUser;
    }

    public List<Team> Teams { get; private set; } = new();
    public List<User> Users { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        await LoadAsync(actor);
        return Page();
    }

    public async Task<IActionResult> OnPostCreateAsync(string name)
    {
        try
        {
            var team = await _teams.CreateTeamAsync(name);
            TempData["Success"] = $"Team \"{team.Name}\" created.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRenameAsync(int id, string name)
    {
        try
        {
            var ok = await _teams.RenameTeamAsync(id, name);
            if (ok) TempData["Success"] = "Team renamed.";
            else TempData["Error"] = "Team not found.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var ok = await _teams.DeleteTeamAsync(id);
        if (ok) TempData["Success"] = "Team deleted.";
        else TempData["Error"] = "Team not found.";

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAssignUserAsync(int teamId, int userId)
    {
        var ok = await _teams.AssignUserAsync(teamId, userId);
        if (ok) TempData["Success"] = "User added to the team.";
        else TempData["Error"] = "Team or user not found.";

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoveUserAsync(int teamId, int userId)
    {
        var ok = await _teams.RemoveUserAsync(teamId, userId);
        if (ok) TempData["Success"] = "User removed from the team.";
        else TempData["Error"] = "User is not in this team.";

        return RedirectToPage();
    }

    private async Task LoadAsync(User actor)
    {
        Teams = await _teams.GetAllAsync();
        var result = await _users.GetAllAsync(actor);
        Users = result.Value?
            .Where(user => user.Role == Roles.SupportTeam)
            .ToList()
            ?? new List<User>();
    }
}