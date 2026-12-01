using CAMPUS.BLL.Common;
using CAMPUS.BLL.Interfaces;
using CAMPUS.DOMAIN.Formatting;
using CAMPUS.DOMAIN.Interface;
using CAMPUS.PL.Models;
using Microsoft.AspNetCore.Mvc;
using CAMPUS.DOMAIN.Enums;

namespace CAMPUS.PL.Pages.Requests;

// Edit request: the reporter proposes changes while the request is open and not assigned (FR-04).
// The changes are only applied after a facilities manager approves them.
//[Authorize(Roles = Roles.Employee || Roles.Admin || Roles.Manager)]
public class EditModel : RequestFormPageModel
{
    private readonly IRequestService _requests;
    private readonly IEditApprovalService _approvals;
    private readonly ICurrentUserService _currentUser;

    public EditModel(IRequestService requests, IEditApprovalService approvals, ICurrentUserService currentUser, ILookupService lookups)
        : base(lookups)
    {
        _requests = requests;
        _approvals = approvals;
        _currentUser = currentUser;
    }

    // Shows the form filled with the current request, if the reporter may still edit it.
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

        var request = result.Value!;
        if (!_requests.GetPermissions(request, actor).CanEdit)
        {
            TempData["Error"] = Messages.RequestLocked;
            return RedirectToPage("/Requests/Details", new { id });
        }

        // One edit at a time: earlier changes must be approved or rejected first.
        if (await _approvals.HasPendingAsync(id))
        {
            TempData["Error"] = Messages.EditAlreadyPending;
            return RedirectToPage("/Requests/Details", new { id });
        }

        ViewData["RefCode"] = id.ToRefCode();
        Input = RequestInputModel.FromRequest(request);
        await LoadListsAsync();
        return Page();
    }

    // Sends the changes to the facilities manager for approval and handles the result.
    public async Task<IActionResult> OnPostAsync(int id)
    {
        ViewData["RefCode"] = id.ToRefCode();

        if (!ModelState.IsValid)
        {
            await LoadListsAsync();
            return Page();
        }

        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        var result = await _approvals.ProposeAsync(id, Input.ToRequestInput(), actor);

        switch (result.Kind)
        {
            case ResultKind.Forbidden:
                return RedirectToPage("/Account/AccessDenied");

            case ResultKind.NotFound:
                TempData["Error"] = result.Error;
                return RedirectToPage("/Index");

            case ResultKind.Invalid when result.Field is not null:
                // A field error: show the form again with the error under that field.
                ModelState.AddModelError($"Input.{result.Field}", result.Error!);
                await LoadListsAsync();
                return Page();

            case ResultKind.Invalid:
                // A rule error, for example RequestLocked or EditAlreadyPending: back to the details with the message.
                TempData["Error"] = result.Error;
                return RedirectToPage("/Requests/Details", new { id });
        }

        TempData["Success"] = Messages.EditSentForApproval;
        return RedirectToPage("/Requests/Details", new { id });
    }
}