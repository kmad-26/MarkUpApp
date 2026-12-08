using MarkUpApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MarkUpApp.Pages.NotecardPages;

public class EditModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public EditModel(MarkUpAppContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Notecard Notecard { get; set; } = default!;

    [BindProperty]
    public List<int> SelectedTagIds { get; set; } = new();

    public SelectList AvailableTags { get; set; } = default!;

    public SelectList AvailableGroups { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        // Load the Notecard and its existing tag relationships.
        var notecard = await _context.Notecard
            .Include(n => n.NoteTags)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (notecard is null)
        {
            return NotFound();
        }

        Notecard = notecard;

        // Preselect the tags currently assigned to this Notecard.
        SelectedTagIds = notecard.NoteTags
            .Select(nt => nt.TagId)
            .ToList();

        await LoadSelectionListsAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Retrieve the existing Notecard and its current tag relationships.
        var existingNotecard = await _context.Notecard
            .Include(n => n.NoteTags)
            .FirstOrDefaultAsync(n => n.Id == Notecard.Id);

        if (existingNotecard is null)
        {
            return NotFound();
        }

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

        if (!ModelState.IsValid)
        {
            await LoadSelectionListsAsync();
            return Page();
        }

        // Update the Notecard's editable fields.
        existingNotecard.Title = Notecard.Title;
        existingNotecard.bodyText = Notecard.bodyText;
        existingNotecard.GroupId = Notecard.GroupId;

        // Automatically record the modification date.
        existingNotecard.dateUpdated = DateTime.UtcNow;

        // Remove duplicate selections and check that submitted Tags exist.
        var selectedIds = SelectedTagIds.Distinct().ToList();

        var validTagIds = await _context.Tags
            .Where(t => selectedIds.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync();

        if (validTagIds.Count != selectedIds.Count)
        {
            ModelState.AddModelError(
                nameof(SelectedTagIds),
                "One or more selected tags are invalid."
            );

            await LoadSelectionListsAsync();
            return Page();
        }

        // Remove associations for Tags that were deselected.
        var tagsToRemove = existingNotecard.NoteTags
            .Where(nt => !selectedIds.Contains(nt.TagId))
            .ToList();

        _context.NoteTags.RemoveRange(tagsToRemove);

        // Add associations for newly selected Tags.
        var existingTagIds = existingNotecard.NoteTags
            .Select(nt => nt.TagId)
            .ToList();

        foreach (var tagId in selectedIds)
        {
            if (!existingTagIds.Contains(tagId))
            {
                existingNotecard.NoteTags.Add(new NoteTag
                {
                    NotecardId = existingNotecard.Id,
                    TagId = tagId
                });
            }
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!NotecardExists(Notecard.Id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToPage("./Index");
    }

    // Loads the available Tags and Groups.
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
            "Name",
            Notecard.GroupId
        );
    }

    private bool NotecardExists(int id)
    {
        return _context.Notecard.Any(e => e.Id == id);
    }
}