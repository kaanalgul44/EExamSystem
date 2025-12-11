using System;
using System.ComponentModel.DataAnnotations;

namespace EExamSystem.Models
{
    public class Announcement
    {
        [Key]
        public int AnnouncementId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string? PostedBy { get; set; } // Username of who posted

        public DateTime PostedDate { get; set; } = DateTime.Now;
    }
}
