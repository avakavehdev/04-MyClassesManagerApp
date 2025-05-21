using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MCM_Core.Data.Model
{
    public class Class
    {
        [Key]
        public Guid ID { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public decimal CostPerHour { get; set; }
        [ForeignKey(nameof(Teacher))]
        public Guid TeacherID { get; set; }
        public Teacher Teacher { get; set; }
        public ICollection<ClassDay> ClassDays { get; set; } = new List<ClassDay>();
    }
}
