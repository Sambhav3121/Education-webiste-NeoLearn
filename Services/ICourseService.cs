using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Neo.DTO;

namespace Neo.BLL
{
    public interface ICourseService
    {
        Task<CourseDto> CreateCourseAsync(CreateCourseDto dto, Guid createdBy);
        Task<CourseDto> GetCourseByIdAsync(int id);
        Task<List<CourseDto>> GetAllCoursesAsync();
        Task<List<CourseDto>> GetCoursesByTeacherAsync(Guid teacherId);
        Task<bool> DeleteCourseAsync(int id);
    }
}
