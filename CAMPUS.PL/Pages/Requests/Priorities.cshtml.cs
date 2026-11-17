using CAMPUS.DAL;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.PL.Pages.Requests
{
    [Authorize(Roles = nameof(Roles.FacilitiesManager))]
    public class PrioritiesModel : PageModel
    {
        private readonly CampusDbContext _context;

        public PrioritiesModel(CampusDbContext context)
        {
            _context = context;
        }

        public IList<ServiceRequest> Requests { get; private set; } = [];

        public async Task OnGetAsync()
        {
            await LoadRequestsAsync();
        }

        public async Task<IActionResult> OnPostAsync(int id, Priority priority)
        {
            if (!Enum.IsDefined(priority))
            {
                return BadRequest();
            }

            var request = await _context.ServiceRequests
                .FirstOrDefaultAsync(serviceRequest => serviceRequest.Id == id);

            if (request is null)
            {
                return NotFound();
            }

            request.Priority = priority;
            request.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"Priority for request #{request.Id} was changed to {priority}.";

            return RedirectToPage();
        }

        private async Task LoadRequestsAsync()
        {
            Requests = await _context.ServiceRequests
                .AsNoTracking()
                .Include(request => request.Category)
                .Include(request => request.Campus)
                .Include(request => request.Reporter)
                .OrderByDescending(request => request.Priority)
                .ThenByDescending(request => request.CreatedAt)
                .ToListAsync();
        }
    }
}