
using MarkUpApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MarkUpApp.Pages.NotecardPages;

public class IndexModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public IndexModel(MarkUpAppContext context)
    {
        _context = context;
    }

    public IList<Notecard> Notecard { get; set; } = default!;

    // Search and filter properties.

    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? SelectedGroupId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? SelectedTagId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SortOrder { get; set; } = "newest";

    // Dropdown selection lists.

    public SelectList AvailableGroups { get; set; } = default!;

    public SelectList AvailableTags { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var notecards = _context.Notecard
            .AsNoTracking()
            .Include(n => n.Group)
                .ThenInclude(g => g!.ParentGroup)
            .Include(n => n.NoteTags)
                .ThenInclude(nt => nt.Tag)
            .AsQueryable();

        // Search by title or content.
        if (!string.IsNullOrWhiteSpace(SearchString))
        {
            var search = SearchString.Trim();

            notecards = notecards.Where(n =>
                (n.Title != null &&
                    n.Title.Contains(search)) ||

                (n.bodyText != null &&
                    n.bodyText.Contains(search)));
        }

        // Filter by assigned Group.
        if (SelectedGroupId.HasValue)
        {
            notecards = notecards.Where(n =>
                n.GroupId == SelectedGroupId.Value);
        }

        // Filter by reusable Tag.
        if (SelectedTagId.HasValue)
        {
            notecards = notecards.Where(n =>
                n.NoteTags.Any(nt =>
                    nt.TagId == SelectedTagId.Value));
        }

        // Sort the filtered Notecards.
        notecards = SortOrder switch
        {
            "oldest" => notecards
                .OrderBy(n => n.dateCreated),

            "title" => notecards
                .OrderBy(n => n.Title),

            "updated" => notecards
                .OrderByDescending(n =>
                    n.dateUpdated == default(DateTime)
                        ? n.dateCreated
                        : n.dateUpdated),

            _ => notecards
                .OrderByDescending(n => n.dateCreated)
        };

        // Populate Group dropdown.
        var groups = await _context.Groups
            .AsNoTracking()
            .Include(g => g.ParentGroup)
            .OrderBy(g => g.Name)
            .ToListAsync();

        AvailableGroups = new SelectList(
            groups.Select(g => new
            {
                g.Id,

                DisplayName = g.ParentGroup != null
                    ? g.ParentGroup.Name + " / " + g.Name
                    : g.Name
            })
            .OrderBy(g => g.DisplayName),
            "Id",
            "DisplayName",
            SelectedGroupId
        );

        // Populate Tag dropdown.
        AvailableTags = new SelectList(
            await _context.Tags
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .ToListAsync(),
            "Id",
            "Name",
            SelectedTagId
        );

        // Execute the final query.
        Notecard = await notecards.ToListAsync();
    }
}
