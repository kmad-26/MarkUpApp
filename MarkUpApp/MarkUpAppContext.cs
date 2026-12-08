using MarkUpApp.Models;
using Microsoft.EntityFrameworkCore;
//using System.Text.RegularExpressions;

public class MarkUpAppContext(DbContextOptions<MarkUpAppContext> options) : DbContext(options)
{
    public DbSet<MarkUpApp.Models.Notecard> Notecard { get; set; } = default!;

    public DbSet<MarkUpApp.Models.Group> Groups { get; set; } = default!;
    public DbSet<Tag> Tags { get; set; } = default!;
    public DbSet<NoteTag> NoteTags { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Group>()
            .HasOne(g => g.ParentGroup)
            .WithMany(g => g.ChildGroups)
            .HasForeignKey(g => g.ParentGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<NoteTag>()
            .HasKey(nt => new { nt.NotecardId, nt.TagId });

        modelBuilder.Entity<NoteTag>()
            .HasOne(nt => nt.Notecard)
            .WithMany(n => n.NoteTags)
            .HasForeignKey(nt => nt.NotecardId);

        modelBuilder.Entity<NoteTag>()
            .HasOne(nt => nt.Tag)
            .WithMany(t => t.NoteTags)
            .HasForeignKey(nt => nt.TagId);
    }
}