using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MarkUpApp.Models;

namespace MarkUpApp.Pages.GroupPages;

public class IndexModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public IndexModel(MarkUpAppContext context)
    {
        _context = context;
    }

    public IList<Group> Group { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Group = await _context.Groups
            .Include(g => g.ParentGroup)
            .Include(g => g.ChildGroups)
            .Include(g => g.Notes)
            .OrderBy(g => g.Name)
            .ToListAsync();
    }
}