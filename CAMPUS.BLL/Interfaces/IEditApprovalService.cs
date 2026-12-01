using CAMPUS.BLL.Common;
using CAMPUS.BLL.Models;
using CAMPUS.DOMAIN.Entities;

namespace CAMPUS.BLL.Interfaces;

public interface IEditApprovalService
{
    // The reporter proposes changes to their open, unassigned request. Nothing changes until it's approved.
    Task<ServiceResult> ProposeAsync(int requestId, RequestInput input, User actor);

    // True when the request has changes waiting for approval.
    Task<bool> HasPendingAsync(int requestId);

    // All changes waiting for approval, oldest first; for facilities managers and administrators.
    Task<ServiceResult<List<RequestEdit>>> GetPendingAsync(User actor);

    // Copies the proposed values onto the request.
    Task<ServiceResult> ApproveAsync(int editId, User actor);

    // Throws the proposed values away; the request stays as it was.
    Task<ServiceResult> RejectAsync(int editId, User actor);
}
