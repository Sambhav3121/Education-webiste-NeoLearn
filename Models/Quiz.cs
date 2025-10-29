using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Neo.Models
{
    public class Quiz
    {
        [Key]
        public int QuizId { get; set; }

        [Required]
        public string QuestionText { get; set; }     // The question text

        public string OptionsJson { get; set; }      // Stored as JSON array of options

        public int CorrectOptionIndex { get; set; }  // Index of correct answer

        // Relationships
        [ForeignKey("Lesson")]
        public int LessonId { get; set; }
        public Lesson Lesson { get; set; }
    }
}
