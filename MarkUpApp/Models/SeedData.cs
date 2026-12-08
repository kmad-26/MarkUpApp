using Microsoft.EntityFrameworkCore;

namespace MarkUpApp.Models;


public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MarkUpAppContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MarkUpAppContext>>()))
        {
            if (context == null || context.Notecard == null)
            {
                throw new ArgumentNullException("Null MarkUpAppContext");
            }

            // Look for any Notecards.
            if (context.Notecard.Any())
            {
                return;   // DB has been seeded
            }
            context.Notecard.AddRange(
                new Notecard
                {
                    Title = "Sample Notecard 1",
                    dateCreated = new DateTime(2026, 11, 25),
                    dateUpdated = new DateTime(2026, 11, 25),
                    bodyText = "This is the body of sample notecard 1.",
                },
                new Notecard
                {
                    Title = "Sample Notecard 2",
                    dateCreated = new DateTime(2026, 11, 26),
                    dateUpdated = new DateTime(2026, 11, 28),
                    bodyText = "This is the body of sample notecard 2.",
                }
            );
            context.SaveChanges();
        }
    }

}
