using System.Globalization;
using System.Text;
using CAMPUS.DAL;
using CAMPUS.DOMAIN.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.PL.Pages.Reports;

[Authorize(Roles = nameof(Roles.FacilitiesManager))]
public class IndexModel : PageModel
{
    private readonly CampusDbContext _context;

    public IndexModel(CampusDbContext context)
    {
        _context = context;
    }

    public int TotalRequests { get; private set; }

    public int OpenRequests { get; private set; }

    public int ResolvedRequests { get; private set; }

    public int UrgentRequests { get; private set; }

    public async Task OnGetAsync()
    {
        TotalRequests = await _context.ServiceRequests.CountAsync();

        OpenRequests = await _context.ServiceRequests
            .CountAsync(request => request.Status == RequestStatus.Open);

        ResolvedRequests = await _context.ServiceRequests
            .CountAsync(request => request.Status == RequestStatus.Resolved);

        UrgentRequests = await _context.ServiceRequests
            .CountAsync(request => request.Priority == Priority.Urgent);
    }

    public async Task<IActionResult> OnGetDownloadAsync()
    {
        var requests = await _context.ServiceRequests
            .AsNoTracking()
            .Include(request => request.Category)
            .Include(request => request.Campus)
            .Include(request => request.Reporter)
            .Include(request => request.AssignedTeam)
            .OrderByDescending(request => request.Priority)
            .ThenByDescending(request => request.CreatedAt)
            .ToListAsync();

        var csv = new StringBuilder();

        csv.AppendLine(
            "Id,Title,Description,Category,Campus,Location,Priority,Status,Reporter,Assigned Team,Created At,Updated At,Resolved At");

        foreach (var request in requests)
        {
            csv.AppendLine(string.Join(",",
                EscapeCsv(request.Id.ToString(CultureInfo.InvariantCulture)),
                EscapeCsv(request.Title),
                EscapeCsv(request.Description),
                EscapeCsv(request.Category?.Name),
                EscapeCsv(request.Campus?.Name),
                EscapeCsv(request.Location),
                EscapeCsv(request.Priority.ToString()),
                EscapeCsv(request.Status.ToString()),
                EscapeCsv(request.Reporter?.Name),
                EscapeCsv(request.AssignedTeam?.Name),
                EscapeCsv(request.CreatedAt.ToString("O", CultureInfo.InvariantCulture)),
                EscapeCsv(request.UpdatedAt?.ToString("O", CultureInfo.InvariantCulture)),
                EscapeCsv(request.ResolvedAt?.ToString("O", CultureInfo.InvariantCulture))));
        }

        var fileName = $"campus-request-report-{DateTime.UtcNow:yyyyMMdd-HHmmss}.csv";
        var content = Encoding.UTF8.GetBytes(csv.ToString());

        return File(content, "text/csv; charset=utf-8", fileName);
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var sanitizedValue = value;

        if (sanitizedValue[0] is '=' or '+' or '-' or '@')
        {
            sanitizedValue = $"'{sanitizedValue}";
        }

        return $"\"{sanitizedValue.Replace("\"", "\"\"")}\"";
    }
}