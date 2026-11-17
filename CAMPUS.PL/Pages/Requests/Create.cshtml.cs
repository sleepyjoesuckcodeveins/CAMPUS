using CAMPUS.BLL.Common;
using CAMPUS.BLL.Interfaces;
using CAMPUS.DOMAIN.Formatting;
using CAMPUS.DOMAIN.Interface;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.PL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CAMPUS.PL.Pages.Requests;

// New request: an employee reports an issue (FR-03).
//[Authorize(Roles = Roles.Employee || Roles.Admin || Roles.Manager)]
public class CreateModel : RequestFormPageModel
{
    private readonly IRequestService _requests;
    private readonly ICurrentUserService _currentUser;
    private readonly IImageService _images;
    public CreateModel(IRequestService requests, ICurrentUserService currentUser, ILookupService lookups, IImageService images)
        : base(lookups)
    {
        _requests = requests;
        _currentUser = currentUser;
        _images = images;
    }

    // The photo from the form
    [BindProperty]
    public IFormFile? Photo { get; set; }

    // Shows the empty form with both dropdowns filled.
    public async Task OnGetAsync()
    {
        await LoadListsAsync();
    }

    // Sends the form to the service and handles the result.
    public async Task<IActionResult> OnPostAsync()
    {
        // 1. The quick check from the attributes on RequestInputModel
        if (!ModelState.IsValid)
        {
            await LoadListsAsync();
            return Page();
        }

        // 1b. Check the photo before we save anything
        if (Photo is not null)
        {
            var photoError = _images.Validate(Photo.ContentType, Photo.Length);
            if (photoError is not null)
            {
                ModelState.AddModelError(nameof(Photo), photoError);
                await LoadListsAsync();
                return Page();
            }
        }

        // 2. Who is logged in? Nobody: go to the login first.
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        // 3. The real check and the save, in the service
        var result = await _requests.CreateAsync(Input.ToRequestInput(), actor);

        switch (result.Kind)
        {
            case ResultKind.Forbidden:
                return RedirectToPage("/Account/AccessDenied");

            case ResultKind.NotFound:
                TempData["Error"] = result.Error;
                return RedirectToPage("/Index");

            case ResultKind.Invalid:
                // A field error goes under that field; otherwise at the top of the form.
                var key = result.Field is null ? string.Empty : $"Input.{result.Field}";
                ModelState.AddModelError(key, result.Error!);
                await LoadListsAsync();
                return Page();
        }

        // 3b. Save the photo with the new request
        if (Photo is not null)
        {
            using var stream = new MemoryStream();
            await Photo.CopyToAsync(stream);
            await _images.UploadAsync(result.Value, Photo.FileName, Photo.ContentType, stream.ToArray());
        }

        // 4. Success: back to My requests with the REQ code
        TempData["Success"] = string.Format(Messages.RequestCreated, result.Value.ToRefCode());
        return RedirectToPage("/Requests/Mine");
    }
}