using System.Collections.Generic;
using System.Threading.Tasks;
using Neo.DTO;
using Neo.Models;

namespace Neo.BLL
{
    public interface ILessonService
    {
        Task<Lesson> AddLessonAsync(int moduleId, CreateLessonDto dto);
        Task<IEnumerable<Lesson>> GetLessonsAsync(int moduleId);
        Task<Lesson> UpdateLessonAsync(int lessonId, UpdateLessonDto dto);
        Task<bool> DeleteLessonAsync(int lessonId);
    }
}
