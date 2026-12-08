using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MarkUpApp.Models;

namespace MarkUpApp.Pages.GroupPages;

public class EditModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public EditModel(MarkUpAppContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Group Group { get; set; } = default!;

    public SelectList ParentGroups { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var group = await _context.Groups
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group is null)
        {
            return NotFound();
        }

        Group = group;

        await LoadParentGroupsAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Check that the Group being edited exists.
        var existingGroup = await _context.Groups
            .FirstOrDefaultAsync(g => g.Id == Group.Id);

        if (existingGroup is null)
        {
            return NotFound();
        }

        // A Group with children cannot become a child itself.
        bool hasChildren = await _context.Groups
            .AnyAsync(g => g.ParentGroupId == Group.Id);

        if (hasChildren && Group.ParentGroupId.HasValue)
        {
            ModelState.AddModelError(
                "Group.ParentGroupId",
                "A Group with child Groups cannot be assigned a parent."
            );
        }

        // Check that the selected parent is valid.
        if (Group.ParentGroupId.HasValue)
        {
            bool validParent = await _context.Groups.AnyAsync(
                g => g.Id == Group.ParentGroupId.Value
                     && g.Id != Group.Id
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

        // Update only the editable properties.
        existingGroup.Name = Group.Name;
        existingGroup.ParentGroupId = Group.ParentGroupId;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GroupExists(Group.Id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToPage("./Index");
    }

    private async Task LoadParentGroupsAsync()
    {
        var parentGroups = await _context.Groups
            .Where(g => g.ParentGroupId == null)
            .Where(g => g.Id != Group.Id)
            .OrderBy(g => g.Name)
            .ToListAsync();

        ParentGroups = new SelectList(
            parentGroups,
            "Id",
            "Name",
            Group.ParentGroupId
        );
    }

    private bool GroupExists(int id)
    {
        return _context.Groups.Any(g => g.Id == id);
    }
}