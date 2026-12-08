using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MarkUpApp.Models;

namespace MarkUpApp.Pages.TagPages;

public class IndexModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public IndexModel(MarkUpAppContext context)
    {
        _context = context;
    }

    public IList<Tag> Tag { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Tag = await _context.Tags
            .AsNoTracking()
            .Include(t => t.NoteTags)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }
}
