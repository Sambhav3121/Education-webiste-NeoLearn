using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Neo.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        // ✅ Step 2: add the CreatedBy column but skip FK for now
        [Required]
        public Guid CreatedBy { get; set; }

        // ❌ Temporarily comment this out to avoid FK error during migration
        // [ForeignKey(nameof(CreatedBy))]
        // public User? Creator { get; set; }

        public ICollection<CourseVideo> Videos { get; set; } = new List<CourseVideo>();
        public ICollection<Module> Modules { get; set; } = new List<Module>();
    }
}
