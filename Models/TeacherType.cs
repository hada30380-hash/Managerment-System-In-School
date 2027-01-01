using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_School.Models
{
    public class TeacherType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TeacherTypeId { get; set; }
        [Required]
        [StringLength(100)]
        [MaxLength(100)]
        public string TeacherTypeName { get; set; } = "";
        public string? Description { get; set; }
        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>(); //Navigation Property
    }
}