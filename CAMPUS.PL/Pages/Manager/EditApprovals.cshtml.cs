using CAMPUS.BLL.Common;
using CAMPUS.BLL.Interfaces;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Formatting;
using CAMPUS.DOMAIN.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CAMPUS.PL.Pages.Manager;

// Edit approvals: the facilities manager approves or rejects the changes employees proposed.
[Authorize(Roles = nameof(Roles.FacilitiesManager) + "," + nameof(Roles.Administrator))]
public class EditApprovalsModel : PageModel
{
    private readonly IEditApprovalService _approvals;
    private readonly ICurrentUserService _currentUser;

    public EditApprovalsModel(IEditApprovalService approvals, ICurrentUserService currentUser)
    {
        _approvals = approvals;
        _currentUser = currentUser;
    }

    public List<RequestEdit> Edits { get; private set; } = new();

    // Loads every edit that waits for approval.
    public async Task<IActionResult> OnGetAsync()
    {
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        var result = await _approvals.GetPendingAsync(actor);
        if (result.Kind == ResultKind.Forbidden)
            return RedirectToPage("/Account/AccessDenied");

        Edits = result.Value!;
        return Page();
    }

    // requestId is only used for the REQ code in the success message.
    public async Task<IActionResult> OnPostApproveAsync(int editId, int requestId)
    {
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        var result = await _approvals.ApproveAsync(editId, actor);
        return Handle(result, string.Format(Messages.EditApproved, requestId.ToRefCode()));
    }

    public async Task<IActionResult> OnPostRejectAsync(int editId, int requestId)
    {
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        var result = await _approvals.RejectAsync(editId, actor);
        return Handle(result, string.Format(Messages.EditRejected, requestId.ToRefCode()));
    }

    // The same handling for both buttons: forbidden, error or success, then back to the list.
    private IActionResult Handle(ServiceResult result, string successMessage)
    {
        if (result.Kind == ResultKind.Forbidden)
            return RedirectToPage("/Account/AccessDenied");

        if (result.Succeeded)
            TempData["Success"] = successMessage;
        else
            TempData["Error"] = result.Error;

        return RedirectToPage();
    }
}
