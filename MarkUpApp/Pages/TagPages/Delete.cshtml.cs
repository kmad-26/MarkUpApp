using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MarkUpApp.Models;

namespace MarkUpApp.Pages.TagPages;

public class DeleteModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public DeleteModel(MarkUpAppContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Tag Tag { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var tag = await _context.Tags.FirstOrDefaultAsync(m => m.Id == id);
        if (tag is null)
        {
            return NotFound();
        }
        else
        {
            Tag = tag;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var tag = await _context.Tags.FindAsync(id);
        if (tag != null)
        {
            Tag = tag;
            _context.Tags.Remove(Tag);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
