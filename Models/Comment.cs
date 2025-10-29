using System;
using System.ComponentModel.DataAnnotations;

namespace Neo.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relationships
        public int LessonId { get; set; }
        public Lesson Lesson { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}
