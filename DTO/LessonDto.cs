using System.Collections.Generic;

namespace Neo.DTO
{
    public class CreateLessonDto
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string VideoUrl { get; set; }

        public List<CreateQuizDto> Quizzes { get; set; } = new();
    }

    public class UpdateLessonDto
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string VideoUrl { get; set; }
    }

    public class LessonDto
    {
        public int LessonId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string VideoUrl { get; set; }
        public List<QuizDto> Quizzes { get; set; } = new();  
    }
}
