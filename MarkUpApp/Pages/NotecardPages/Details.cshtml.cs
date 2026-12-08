using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MarkUpApp.Models;

namespace MarkUpApp.Pages.NotecardPages;

public class DetailsModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public DetailsModel(MarkUpAppContext context)
    {
        _context = context;
    }

    public Notecard Notecard { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var notecard = await _context.Notecard
            .Include(n => n.NoteTags)
                .ThenInclude(nt => nt.Tag)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (notecard is null)
        {
            return NotFound();
        }

        Notecard = notecard;

        return Page();
    }
}