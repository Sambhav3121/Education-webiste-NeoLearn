using System.Collections.Generic;

namespace Neo.DTO
{
    public class CreateQuizDto
    {
        public string QuestionText { get; set; }         // The quiz question
        public List<string> Options { get; set; }        // The possible answer options
        public int CorrectOptionIndex { get; set; }      // Index of correct answer (0-based)
    }
}
