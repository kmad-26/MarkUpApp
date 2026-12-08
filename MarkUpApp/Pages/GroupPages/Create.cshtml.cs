using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MarkUpApp.Models;

namespace MarkUpApp.Pages.GroupPages;

public class CreateModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public CreateModel(MarkUpAppContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Group Group { get; set; } = default!;

    public SelectList ParentGroups { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadParentGroupsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Check that the selected parent exists and is a top-level Group.
        if (Group.ParentGroupId.HasValue)
        {
            bool validParent = await _context.Groups.AnyAsync(
                g => g.Id == Group.ParentGroupId.Value
                     && g.ParentGroupId == null
            );

            if (!validParent)
            {
                ModelState.AddModelError(
                    "Group.ParentGroupId",
                    "Please select a valid top-level parent Group."
                );
            }
        }

        if (!ModelState.IsValid)
        {
            await LoadParentGroupsAsync();
            return Page();
        }

        _context.Groups.Add(Group);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private async Task LoadParentGroupsAsync()
    {
        ParentGroups = new SelectList(
            await _context.Groups
                .Where(g => g.ParentGroupId == null)
                .OrderBy(g => g.Name)
                .ToListAsync(),
            "Id",
            "Name"
        );
    }
}