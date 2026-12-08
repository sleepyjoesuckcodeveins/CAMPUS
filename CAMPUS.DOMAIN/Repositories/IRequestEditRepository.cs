using CAMPUS.DOMAIN.Entities;

namespace CAMPUS.DOMAIN.Repositories;

// The proposed changes to requests that wait for a facilities manager's approval.
public interface IRequestEditRepository
{
    // One edit with its request (and the request's category, campus, reporter and team),
    // the proposed category and campus and the employee who proposed it, or null.
    // Stays tracked, together with its request, so approving can change and save both at once.
    Task<RequestEdit?> GetByIdAsync(int id);

    // True when the request has an edit that hasn't been approved or rejected yet.
    Task<bool> HasPendingAsync(int requestId);

    // All edits that wait for approval, oldest first, with the same related data as GetByIdAsync.
    Task<List<RequestEdit>> GetPendingAsync();

    // Adds and saves the edit; afterwards edit.Id is filled in.
    Task AddAsync(RequestEdit edit);

    // Saves the changes of an edit loaded with GetByIdAsync, and of its tracked request.
    Task UpdateAsync(RequestEdit edit);
}
