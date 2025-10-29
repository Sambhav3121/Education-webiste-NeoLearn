using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Neo.Models
{
    public class Lesson
    {
        [Key]
        public int LessonId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Content { get; set; }

        public string VideoUrl { get; set; }

        public int ModuleId { get; set; }
        public Module Module { get; set; }

        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
