using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EExamSystem.Models
{
    public class Exam
    {
        [Key]
        public int ExamId { get; set; }

        [Required]
        [StringLength(100)]
        public string ExamName { get; set; } = string.Empty;

        public DateTime ExamDate { get; set; } = DateTime.Now;

        [Display(Name = "Submission Deadline")]
        public DateTime? Deadline { get; set; }

        public string? ExamFilePath { get; set; }

        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}
