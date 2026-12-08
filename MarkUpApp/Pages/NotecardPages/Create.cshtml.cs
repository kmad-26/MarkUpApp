using MarkUpApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MarkUpApp.Pages.NotecardPages;

public class CreateModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public CreateModel(MarkUpAppContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Notecard Notecard { get; set; } = default!;

    [BindProperty]
    public List<int> SelectedTagIds { get; set; } = new();

    public SelectList AvailableTags { get; set; } = default!;

    public SelectList AvailableGroups { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadSelectionListsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Verify that the selected Group exists.
        if (Notecard.GroupId.HasValue)
        {
            bool groupExists = await _context.Groups
                .AnyAsync(g => g.Id == Notecard.GroupId.Value);

            if (!groupExists)
            {
                ModelState.AddModelError(
                    "Notecard.GroupId",
                    "Please select a valid Group."
                );
            }
        }

        // Remove duplicate Tag selections.
        var selectedIds = SelectedTagIds.Distinct().ToList();

        // Verify that all selected Tags exist.
        var validTagIds = await _context.Tags
            .Where(t => selectedIds.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync();

        if (validTagIds.Count != selectedIds.Count)
        {
            ModelState.AddModelError(
                nameof(SelectedTagIds),
                "One or more selected Tags are invalid."
            );
        }

        if (!ModelState.IsValid)
        {
            await LoadSelectionListsAsync();
            return Page();
        }

        // Create a new entity using only permitted fields.
        var now = DateTime.UtcNow;

        var newNotecard = new Notecard
        {
            Title = Notecard.Title,
            bodyText = Notecard.bodyText,
            GroupId = Notecard.GroupId,
            dateCreated = now,
            dateUpdated = now
        };

        // Associate the selected Tags.
        foreach (var tagId in selectedIds)
        {
            newNotecard.NoteTags.Add(new NoteTag
            {
                TagId = tagId
            });
        }

        // Save the Notecard and Tag relationships together.
        _context.Notecard.Add(newNotecard);

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private async Task LoadSelectionListsAsync()
    {
        AvailableTags = new SelectList(
            await _context.Tags
                .OrderBy(t => t.Name)
                .ToListAsync(),
            "Id",
            "Name"
        );

        AvailableGroups = new SelectList(
            await _context.Groups
                .OrderBy(g => g.Name)
                .ToListAsync(),
            "Id",
            "Name"
        );
    }
}