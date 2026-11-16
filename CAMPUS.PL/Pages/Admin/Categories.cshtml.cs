using CAMPUS.BLL.Common;
using CAMPUS.BLL.Interfaces;
using CAMPUS.DOMAIN;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace CAMPUS.PL.Pages.Admin;

// Manage categories: the administrator adds, renames and deletes categories (FR-10).
public class CategoriesModel : PageModel
{
    private readonly ICategoryService _categories;
    private readonly ICurrentUserService _currentUser;

    public CategoriesModel(ICategoryService categories, ICurrentUserService currentUser)
    {
        _categories = categories;
        _currentUser = currentUser;
    }

    public List<Category> Categories { get; private set; } = new();

    // The field for a new category
    [BindProperty]
    [Display(Name = "New category")]
    public string? NewName { get; set; }

    // The field for renaming a category
    [BindProperty]
    public string? Name { get; set; }

    // Shows the list. Only the administrator may open this page.
    public async Task<IActionResult> OnGetAsync()
    {
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();
        if (actor.Role != Roles.Administrator) return RedirectToPage("/Account/AccessDenied");

        Categories = await _categories.GetAllAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        var result = await _categories.CreateAsync(NewName, actor);

        // A wrong name is shown under the "new category" field
        if (result.Kind == ResultKind.Invalid)
        {
            ModelState.AddModelError(nameof(NewName), result.Error!);
            Categories = await _categories.GetAllAsync();
            return Page();
        }

        return Handle(result, Messages.CategoryCreated);
    }

    public async Task<IActionResult> OnPostRenameAsync(int id)
    {
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        var result = await _categories.RenameAsync(id, Name, actor);
        return Handle(result, Messages.CategoryUpdated);
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var actor = await _currentUser.GetUserAsync();
        if (actor is null) return Challenge();

        var result = await _categories.DeleteAsync(id, actor);
        return Handle(result, Messages.CategoryDeleted);
    }

    // The same handling for every action: forbidden, error or success.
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