using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Neo.Data;
using Neo.DTO;
using Neo.Models;

namespace Neo.BLL
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;

        public CourseService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Create a new course with creator info
        public async Task<CourseDto> CreateCourseAsync(CreateCourseDto dto, Guid createdBy)
        {
            var course = new Course
            {
                Title = dto.Title,
                Description = dto.Description,
                CreatedBy = createdBy
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description
            };
        }

        public async Task<CourseDto> GetCourseByIdAsync(int id)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return null;

            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description
            };
        }

        public async Task<List<CourseDto>> GetAllCoursesAsync()
        {
            return await _context.Courses
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description
                })
                .ToListAsync();
        }

        // ✅ Filter courses created by specific teacher/admin
        public async Task<List<CourseDto>> GetCoursesByTeacherAsync(Guid teacherId)
        {
            return await _context.Courses
                .Where(c => c.CreatedBy == teacherId)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description
                })
                .ToListAsync();
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
