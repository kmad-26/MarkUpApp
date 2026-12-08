using MarkUpApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MarkUpApp.Pages.NotecardPages;

public class DeleteModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public DeleteModel(MarkUpAppContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Notecard Notecard { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var notecard = await _context.Notecard
            .AsNoTracking()
            .Include(n => n.Group)
                .ThenInclude(g => g!.ParentGroup)
            .Include(n => n.NoteTags)
                .ThenInclude(nt => nt.Tag)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (notecard is null)
        {
            return NotFound();
        }

        Notecard = notecard;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var notecard = await _context.Notecard
            .Include(n => n.NoteTags)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (notecard is null)
        {
            return NotFound();
        }

        // Remove the Notecard's Tag relationships.
        _context.NoteTags.RemoveRange(notecard.NoteTags);

        // Remove the Notecard itself.
        _context.Notecard.Remove(notecard);

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}