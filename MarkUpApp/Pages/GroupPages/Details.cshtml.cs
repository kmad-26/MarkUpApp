using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MarkUpApp.Models;

namespace MarkUpApp.Pages.GroupPages;

public class DetailsModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public DetailsModel(MarkUpAppContext context)
    {
        _context = context;
    }

    public Group Group { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        // Retrieve the Group and its related entities.
        var group = await _context.Groups
            .Include(g => g.ParentGroup)
            .Include(g => g.ChildGroups)
            .Include(g => g.Notes)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group is null)
        {
            return NotFound();
        }

        Group = group;

        return Page();
    }
}