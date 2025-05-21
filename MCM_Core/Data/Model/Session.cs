using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MCM_Core.Data.Model
{

    public class Session
    {
        [Key]
        public Guid ID { get; set; }

        [Required]
        public DateTime Date { get; set; }

        public bool IsHeld { get; set; } = false;


        [ForeignKey(nameof(ClassDay))]
        public Guid ClassDayID { get; set; }
        public ClassDay ClassDay { get; set; } = null!;

        public List<Note> Notes { get; set; } = null!;
    }
}
