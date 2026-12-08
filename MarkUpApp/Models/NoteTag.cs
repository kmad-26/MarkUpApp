namespace MarkUpApp.Models
{
    public class NoteTag
    {
        public int NotecardId { get; set; }

        public Notecard Notecard { get; set; }

        public int TagId { get; set; }

        public Tag Tag { get; set; }
    }
}
