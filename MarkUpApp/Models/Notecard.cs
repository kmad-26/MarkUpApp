using System.ComponentModel.DataAnnotations;

namespace MarkUpApp.Models
{
    public class Notecard
    {
        public int Id { get; set; }

        [Required]
        [StringLength(75, MinimumLength = 2,
            ErrorMessage = "Title must be between 2 and 75 characters.")]
        public string? Title { get; set; }

        [Display(Name = "Content")]
        [DataType(DataType.MultilineText)]
        public string? bodyText { get; set; }

        [Display(Name = "Date Created")]
        [DataType(DataType.Date)]
        public DateTime dateCreated { get; set; }

        [Display(Name = "Last Updated")]
        [DataType(DataType.Date)]
        public DateTime dateUpdated { get; set; }

        // Group relationship.
        public int? GroupId { get; set; }

        public Group? Group { get; set; }

        // Reusable Tag relationships.
        public ICollection<NoteTag> NoteTags { get; set; }
            = new List<NoteTag>();
    }
}