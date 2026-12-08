using MarkUpApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MarkUpApp.ViewComponents;

public class GroupSidebarViewComponent : ViewComponent
{
    private readonly MarkUpAppContext _context;

    public GroupSidebarViewComponent(MarkUpAppContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        // Retrieve top-level Groups and their immediate children.
        var groups = await _context.Groups
            .AsNoTracking()
            .Where(g => g.ParentGroupId == null)
            .Include(g => g.ChildGroups)
            .OrderBy(g => g.Name)
            .ToListAsync();

        return View(groups);
    }
}