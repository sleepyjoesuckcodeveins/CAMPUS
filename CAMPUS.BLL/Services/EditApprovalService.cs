using CAMPUS.BLL.Common;
using CAMPUS.BLL.Interfaces;
using CAMPUS.BLL.Models;
using CAMPUS.BLL.Rules;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Repositories;

namespace CAMPUS.BLL.Services;

// Editing a request with the facilities manager's permission: the employee proposes changes,
// a facilities manager or administrator approves or rejects them. One approval covers one edit.
public class EditApprovalService : IEditApprovalService
{
    private readonly IServiceRequestRepository _requests;
    private readonly IRequestEditRepository _edits;
    private readonly ILookupRepository _lookups;
    private readonly TimeProvider _time;

    public EditApprovalService(
        IServiceRequestRepository requests,
        IRequestEditRepository edits,
        ILookupRepository lookups,
        TimeProvider time)
    {
        _requests = requests;
        _edits = edits;
        _lookups = lookups;
        _time = time;
    }

    // Stores the reporter's changes as a pending edit, while the request is open and unassigned.
    public async Task<ServiceResult> ProposeAsync(int requestId, RequestInput input, User actor)
    {
        var request = await _requests.GetByIdAsync(requestId);
        if (request is null)
            return ServiceResult.NotFound(Messages.RequestNotFound);

        if (request.ReporterId != actor.Id)
            return ServiceResult.Forbidden();

        if (!RequestRules.IsEditable(request))
            return ServiceResult.Invalid(Messages.RequestLocked);

        // Only one edit at a time: the manager approves one edit, not a stack of them.
        if (await _edits.HasPendingAsync(requestId))
            return ServiceResult.Invalid(Messages.EditAlreadyPending);

        var check = RequestRules.Validate(input);
        if (!check.Succeeded)
            return check;

        var exists = await CheckCategoryAndCampusAsync(input);
        if (!exists.Succeeded)
            return exists;

        await _edits.AddAsync(new RequestEdit
        {
            ServiceRequestId = request.Id,
            Title = input.Title.Trim(),
            Description = input.Description.Trim(),
            CategoryId = input.CategoryId,
            CampusId = input.CampusId,
            Location = input.Location.Trim(),
            Priority = input.Priority,
            Status = EditStatus.Pending,
            ProposedById = actor.Id,
            ProposedAt = Now()
        });

        return ServiceResult.Success();
    }

    public Task<bool> HasPendingAsync(int requestId)
    {
        return _edits.HasPendingAsync(requestId);
    }

    public async Task<ServiceResult<List<RequestEdit>>> GetPendingAsync(User actor)
    {
        if (!AccessRules.CanApproveEdits(actor))
            return ServiceResult<List<RequestEdit>>.Forbidden();

        var edits = await _edits.GetPendingAsync();
        return ServiceResult<List<RequestEdit>>.Success(edits);
    }

    // Copies the proposed values onto the request and closes the edit, in one save.
    public async Task<ServiceResult> ApproveAsync(int editId, User actor)
    {
        if (!AccessRules.CanApproveEdits(actor))
            return ServiceResult.Forbidden();

        var edit = await _edits.GetByIdAsync(editId);
        if (edit is null || edit.Status != EditStatus.Pending)
            return ServiceResult.NotFound(Messages.EditNotFound);

        var request = edit.ServiceRequest;
        if (request is null)
            return ServiceResult.NotFound(Messages.RequestNotFound);

        // The request may have been assigned or started since the employee proposed the changes.
        if (!RequestRules.IsEditable(request))
            return ServiceResult.Invalid(Messages.EditCannotBeApplied);

        var now = Now();
        request.Title = edit.Title;
        request.Description = edit.Description;
        request.CategoryId = edit.CategoryId;
        request.CampusId = edit.CampusId;
        request.Location = edit.Location;
        request.Priority = edit.Priority;
        request.UpdatedAt = now;

        Close(edit, EditStatus.Approved, actor, now);

        // The request is tracked together with the edit, so this saves both.
        await _edits.UpdateAsync(edit);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> RejectAsync(int editId, User actor)
    {
        if (!AccessRules.CanApproveEdits(actor))
            return ServiceResult.Forbidden();

        var edit = await _edits.GetByIdAsync(editId);
        if (edit is null || edit.Status != EditStatus.Pending)
            return ServiceResult.NotFound(Messages.EditNotFound);

        Close(edit, EditStatus.Rejected, actor, Now());

        await _edits.UpdateAsync(edit);
        return ServiceResult.Success();
    }

    private static void Close(RequestEdit edit, EditStatus status, User actor, DateTime now)
    {
        edit.Status = status;
        edit.ReviewedById = actor.Id;
        edit.ReviewedAt = now;
    }

    // The chosen category and campus must exist in the database.
    private async Task<ServiceResult> CheckCategoryAndCampusAsync(RequestInput input)
    {
        if (await _lookups.GetCategoryAsync(input.CategoryId) is null)
            return ServiceResult.Invalid(Messages.CategoryNotFound, nameof(RequestInput.CategoryId));

        if (await _lookups.GetCampusAsync(input.CampusId) is null)
            return ServiceResult.Invalid(Messages.CampusNotFound, nameof(RequestInput.CampusId));

        return ServiceResult.Success();
    }

    // The current time in UTC, from the injected TimeProvider, so tests can fix it.
    private DateTime Now()
    {
        return _time.GetUtcNow().UtcDateTime;
    }
}
