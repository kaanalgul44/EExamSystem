using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EExamSystem.Models
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        public string UserId { get; set; } = string.Empty; // Link to AspNetUsers

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Surname { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        // Teacher approval system: false = pending, true = approved
        public bool IsApproved { get; set; } = false;

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
