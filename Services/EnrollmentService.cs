using Neo.Data;
using Neo.DTO;
using Neo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Neo.BLL
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EnrollmentDto> EnrollAsync(Guid userId, CreateEnrollmentDto dto)
        {
            // Check if already enrolled
            var exists = await _context.Enrollments
                .AnyAsync(e => e.UserId == userId && e.CourseId == dto.CourseId);

            if (exists) return null;

            var enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = dto.CourseId,
                EnrolledAt = DateTime.UtcNow
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            var course = await _context.Courses.FindAsync(dto.CourseId);

            return new EnrollmentDto
            {
                EnrollmentId = enrollment.Id,
                CourseId = course.Id,
                CourseTitle = course.Title,
                CourseDescription = course.Description,
                EnrolledAt = enrollment.EnrolledAt
            };
        }

        public async Task<List<EnrollmentDto>> GetEnrollmentsForUserAsync(Guid userId)
        {
            return await _context.Enrollments
                .Where(e => e.UserId == userId)
                .Include(e => e.Course)
                .Select(e => new EnrollmentDto
                {
                    EnrollmentId = e.Id,
                    CourseId = e.CourseId,
                    CourseTitle = e.Course.Title,
                    CourseDescription = e.Course.Description,
                    EnrolledAt = e.EnrolledAt
                })
                .ToListAsync();
        }

        public async Task<bool> DeleteEnrollmentAsync(int enrollmentId, Guid userId)
        {
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.Id == enrollmentId && e.UserId == userId);

            if (enrollment == null) return false;

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
