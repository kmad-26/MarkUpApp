using System.ComponentModel.DataAnnotations;

namespace MarkUpApp.Models
{
    public class Group
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        // Identifies the parent Group, if one exists.
        public int? ParentGroupId { get; set; }

        // Navigation properties.
        public Group? ParentGroup { get; set; }

        public ICollection<Group> ChildGroups { get; set; }
            = new List<Group>();

        public ICollection<Notecard> Notes { get; set; }
            = new List<Notecard>();
    }
}