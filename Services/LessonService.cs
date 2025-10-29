using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Neo.Data;
using Neo.DTO;
using Neo.Models;

namespace Neo.BLL
{
    public class LessonService : ILessonService
    {
        private readonly ApplicationDbContext _context;
        public LessonService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Add a lesson (with optional videoUrl + quizzes)
        public async Task<Lesson> AddLessonAsync(int moduleId, CreateLessonDto dto)
        {
            var module = await _context.Modules.FindAsync(moduleId);
            if (module == null) return null;

            var lesson = new Lesson
            {
                Title = dto.Title,
                Content = dto.Content,
                VideoUrl = dto.VideoUrl,
                ModuleId = moduleId
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            // ✅ If quizzes provided, create them linked to this lesson
            if (dto.Quizzes != null && dto.Quizzes.Any())
            {
                foreach (var quizDto in dto.Quizzes)
                {
                    var quiz = new Quiz
                    {
                        LessonId = lesson.LessonId,
                        QuestionText = quizDto.QuestionText,
                        OptionsJson = JsonSerializer.Serialize(quizDto.Options),
                        CorrectOptionIndex = quizDto.CorrectOptionIndex
                    };
                    _context.Quizzes.Add(quiz);
                }
                await _context.SaveChangesAsync();
            }

            return lesson;
        }

        // ✅ Get lessons by module, including video & quizzes
        public async Task<IEnumerable<Lesson>> GetLessonsAsync(int moduleId)
        {
            return await _context.Lessons
                .Where(l => l.ModuleId == moduleId)
                .Include(l => l.Quizzes)
                .ToListAsync();
        }

        // ✅ Update lesson (title, content, video)
        public async Task<Lesson> UpdateLessonAsync(int lessonId, UpdateLessonDto dto)
        {
            var lesson = await _context.Lessons.FindAsync(lessonId);
            if (lesson == null) return null;

            lesson.Title = dto.Title;
            lesson.Content = dto.Content;
            lesson.VideoUrl = dto.VideoUrl;  // ✅ Include video update
            await _context.SaveChangesAsync();

            return lesson;
        }

        // ✅ Delete lesson (cascade deletes quizzes)
        public async Task<bool> DeleteLessonAsync(int lessonId)
        {
            var lesson = await _context.Lessons.FindAsync(lessonId);
            if (lesson == null) return false;

            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
