using CAMPUS.BLL.Common;
using CAMPUS.BLL.Interfaces;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Formatting;
using CAMPUS.DOMAIN.Interface;
using CAMPUS.DOMAIN.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace CAMPUS.PL.Pages.Requests;

// Delete request: a facilities manager or administrator confirms before a request is removed.
// Employees can't delete requests.
//[Authorize(Roles = Roles.Employee || Roles.Admin || Roles.Manager)]
public class DeleteModel : PageModel
{
    private readonly IRequestService _requests;
    private readonly ICurrentUserService _currentUser;

    public DeleteModel(IRequestService requests, ICurrentUserService currentUser)
    {
        _requests = requests;
        _currentUser = currentUser;
    }

    // The request shown on the confirmation card.
    public ServiceRequest? Request { get; private set; }

    // Shows the confirmation, if the actor may delete requests.
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        var result = await _requests.GetForViewAsync(id, actor);

        if (result.Kind == ResultKind.Forbidden)
            return RedirectToPage("/Account/AccessDenied");

        if (result.Kind == ResultKind.NotFound)
        {
            TempData["Error"] = result.Error;
            return RedirectToPage("/Index");
        }

        if (!_requests.GetPermissions(result.Value!, actor).CanDelete)
            return RedirectToPage("/Account/AccessDenied");

        Request = result.Value;
        return Page();
    }

    // Deletes the request through the service and handles the result.
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        var result = await _requests.DeleteAsync(id, actor);

        switch (result.Kind)
        {
            case ResultKind.Forbidden:
                return RedirectToPage("/Account/AccessDenied");

            case ResultKind.NotFound:
                TempData["Error"] = result.Error;
                return RedirectToPage("/Index");

        }

        TempData["Success"] = string.Format(Messages.RequestDeleted, id.ToRefCode());
        return RedirectToPage("/Manager/AllRequests");
    }
}