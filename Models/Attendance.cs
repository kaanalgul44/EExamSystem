using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EExamSystem.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student? Student { get; set; }

        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        // Number of classes the student attended
        public int AttendedClasses { get; set; }

        // Total number of classes held
        public int TotalClasses { get; set; }

        // Computed property: Pass if >= 80%
        [NotMapped]
        public bool IsPassed => TotalClasses > 0 && ((double)AttendedClasses / TotalClasses) >= 0.80;

        [NotMapped]
        public double AttendancePercentage => TotalClasses > 0 ? ((double)AttendedClasses / TotalClasses * 100) : 0;

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
