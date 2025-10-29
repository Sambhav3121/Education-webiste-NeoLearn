using System.Collections.Generic;

namespace Neo.DTO
{
    public class QuizDto
    {
        public int QuizId { get; set; }
        public string QuestionText { get; set; }
        public List<string> Options { get; set; }
        public int CorrectOptionIndex { get; set; }
    }
}
