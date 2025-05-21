using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Model
{
    public class Teacher
    {
        [Key]
        public Guid ID { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public ICollection<Class> Classes { get; set; } = new List<Class>();
    }
}
