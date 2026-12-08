using System.ComponentModel.DataAnnotations;

namespace MarkUpApp.Models
{
    public class Tag
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public ICollection<NoteTag> NoteTags { get; set; }
            = new List<NoteTag>();
    }
}
