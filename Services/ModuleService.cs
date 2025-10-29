using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Neo.Data;
using Neo.DTO;
using Neo.Models;

namespace Neo.BLL
{
    public class ModuleService : IModuleService
    {
        private readonly ApplicationDbContext _context;

        public ModuleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Module> AddModuleAsync(int courseId, CreateModuleDto dto)
        {
            // Ensure course exists before adding module
            var courseExists = await _context.Courses.AnyAsync(c => c.Id == courseId);
            if (!courseExists)
                throw new KeyNotFoundException($"Course with ID {courseId} not found.");

            var module = new Module
            {
                Title = dto.Title,
                CourseId = courseId
            };

            _context.Modules.Add(module);
            await _context.SaveChangesAsync();
            return module;
        }

        public async Task<IEnumerable<Module>> GetModulesAsync(int courseId)
        {
            var courseExists = await _context.Courses.AnyAsync(c => c.Id == courseId);
            if (!courseExists)
                throw new KeyNotFoundException($"Course with ID {courseId} not found.");

            return await _context.Modules
                .Where(m => m.CourseId == courseId)
                .Include(m => m.Lessons)
                .ThenInclude(l => l.Quizzes)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Module> UpdateModuleAsync(int moduleId, UpdateModuleDto dto)
        {
            var module = await _context.Modules.FindAsync(moduleId);
            if (module == null)
                throw new KeyNotFoundException($"Module with ID {moduleId} not found.");

            module.Title = dto.Title ?? module.Title;
            await _context.SaveChangesAsync();

            return module;
        }

        public async Task<bool> DeleteModuleAsync(int moduleId)
        {
            var module = await _context.Modules
                .Include(m => m.Lessons)
                .ThenInclude(l => l.Quizzes)
                .FirstOrDefaultAsync(m => m.ModuleId == moduleId);

            if (module == null)
                return false;

            // Remove related lessons and quizzes to avoid FK constraint issues
            if (module.Lessons != null)
            {
                foreach (var lesson in module.Lessons)
                {
                    if (lesson.Quizzes != null)
                        _context.Quizzes.RemoveRange(lesson.Quizzes);
                }
                _context.Lessons.RemoveRange(module.Lessons);
            }

            _context.Modules.Remove(module);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
