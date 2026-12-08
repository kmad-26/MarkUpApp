using MarkUpApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MarkUpApp.Pages.TagPages;

public class CreateModel : PageModel
{
    private readonly MarkUpAppContext _context;

    public CreateModel(MarkUpAppContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Tag Tag { get; set; } = new Tag();

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // NoteTags is managed by the application,
        // not by the user through this form.
        // This removes any entered 'noteTags'
        // from the website form submission.
        ModelState.Remove("Tag.NoteTags");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var tagName = Tag.Name.Trim();

        // Check for duplicate Tag names.
        bool tagExists = await _context.Tags
            .AnyAsync(t => t.Name == tagName);

        if (tagExists)
        {
            ModelState.AddModelError(
                "Tag.Name",
                "A Tag with this name already exists."
            );

            return Page();
        }

        var newTag = new Tag
        {
            Name = tagName
        };

        _context.Tags.Add(newTag);

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
