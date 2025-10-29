using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Neo.Models
{
    public class Module
    {
        [Key]
        public int ModuleId { get; set; }

        [Required]
        public string Title { get; set; }

        // Relationships
        public int CourseId { get; set; }
        public Course Course { get; set; }

        public ICollection<Lesson> Lessons { get; set; }
    }
}
