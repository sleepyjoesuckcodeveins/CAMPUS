using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CAMPUS.PL.Pages.Admin;

[Authorize(Roles = nameof(Roles.Administrator))]
public class TeamsModel : PageModel
{
    private readonly ITeamService _teams;

    public TeamsModel(ITeamService teams)
    {
        _teams = teams;
    }

    public List<Team> Teams { get; private set; } = new();
    public List<User> Users { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Teams = await _teams.GetAllAsync();
        Users = await _teams.GetSupportUsersAsync();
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
}