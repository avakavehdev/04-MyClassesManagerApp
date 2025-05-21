using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MCM_Core.Data.Model
{
    public class Note
    {
        [Key]
        public Guid ID { get; set; }
        public DateTime RegDate { get; set; }

        public string NoteText { get; set; }


        [ForeignKey(nameof(Session))]
        public Guid SessionID { get; set; }
        public Session Session { get; set; }
    }
}
