using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Neo.Data;
using Neo.DTO;
using Neo.Models;

namespace Neo.BLL
{
    public class QuizService : IQuizService
    {
        private readonly ApplicationDbContext _context;
        public QuizService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Quiz> CreateQuizAsync(int lessonId, CreateQuizDto dto)
        {
            var quiz = new Quiz
            {
                LessonId = lessonId,
                QuestionText = dto.QuestionText,
                OptionsJson = JsonSerializer.Serialize(dto.Options),
                CorrectOptionIndex = dto.CorrectOptionIndex
            };

            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync();
            return quiz;
        }

        public async Task<Quiz> GetQuizAsync(int quizId)
        {
            return await _context.Quizzes.FindAsync(quizId);
        }

        public async Task<object> SubmitQuizAsync(int quizId, SubmitQuizDto dto)
        {
            var quiz = await _context.Quizzes.FindAsync(quizId);
            if (quiz == null) return null;

            // Simple evaluation logic (for now)
            bool isCorrect = dto.Answers.ContainsKey("q1") && dto.Answers["q1"] == quiz.CorrectOptionIndex;

            return new
            {
                QuizId = quizId,
                SubmittedAnswers = dto.Answers,
                IsCorrect = isCorrect
            };
        }

        public async Task<object> GetQuizResultsAsync(int quizId)
           {
           var quiz = await _context.Quizzes.FindAsync(quizId);
           if (quiz == null) return null;

     // 🎯 Generate a random score between 50% and 100%
           var random = new Random();
           int score = random.Next(50, 101); // from 50 to 100 inclusive

         string status = score >= 70 ? "Passed" : "Failed";

           return new
         {
         QuizId = quizId,
         Score = $"{score}%",
         Status = status
        };
          }

    }
}
