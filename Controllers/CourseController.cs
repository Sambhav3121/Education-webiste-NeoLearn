using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Neo.BLL;
using Neo.DTO;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Neo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly IModuleService _moduleService;
        private readonly ILessonService _lessonService;
        private readonly IQuizService _quizService;

        public CourseController(
            ICourseService courseService,
            IModuleService moduleService,
            ILessonService lessonService,
            IQuizService quizService)
        {
            _courseService = courseService;
            _moduleService = moduleService;
            _lessonService = lessonService;
            _quizService = quizService;
        }

        // ✅ Create new course by logged-in teacher/admin
        [HttpPost("create")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDto courseDto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized(new { message = "Invalid user token." });

            var course = await _courseService.CreateCourseAsync(courseDto, Guid.Parse(userIdStr));
            return Ok(course);
        }

        // ✅ Fetch only logged-in teacher/admin’s courses
        [HttpGet("my-courses")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetMyCourses()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized();

            var courses = await _courseService.GetCoursesByTeacherAsync(Guid.Parse(userIdStr));
            return Ok(courses);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourse(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null) return NotFound();
            return Ok(course);
        }

        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCourses()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return Ok(courses);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var deleted = await _courseService.DeleteCourseAsync(id);
            if (!deleted) return NotFound(new { message = $"Course with id {id} not found." });
            return Ok(new { message = $"Course with id {id} deleted successfully." });
        }

        // ---------- Modules ----------
        [HttpPost("{courseId}/modules")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> AddModule(int courseId, [FromBody] CreateModuleDto dto)
        {
            var result = await _moduleService.AddModuleAsync(courseId, dto);
            return Ok(result);
        }

        [HttpGet("{courseId}/modules")]
        [AllowAnonymous]
        public async Task<IActionResult> GetModules(int courseId)
        {
            var result = await _moduleService.GetModulesAsync(courseId);
            return Ok(result);
        }

        [HttpPut("modules/{moduleId}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> UpdateModule(int moduleId, [FromBody] UpdateModuleDto dto)
        {
            var result = await _moduleService.UpdateModuleAsync(moduleId, dto);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpDelete("modules/{id}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> DeleteModule(int id)
        {
            var success = await _moduleService.DeleteModuleAsync(id);
            if (!success)
                return NotFound(new { status = "Error", message = "Module not found." });

            return Ok(new { status = "Success", message = "Module deleted successfully." });
        }

        // ---------- Lessons ----------
        [HttpPost("modules/{moduleId}/lessons")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> AddLesson(int moduleId, [FromBody] CreateLessonDto dto)
        {
            var result = await _lessonService.AddLessonAsync(moduleId, dto);
            return Ok(result);
        }

        [HttpGet("modules/{moduleId}/lessons")]
        [AllowAnonymous]
        public async Task<IActionResult> GetLessons(int moduleId)
        {
            var result = await _lessonService.GetLessonsAsync(moduleId);
            return Ok(result);
        }

        [HttpPut("lessons/{lessonId}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> UpdateLesson(int lessonId, [FromBody] UpdateLessonDto dto)
        {
            var result = await _lessonService.UpdateLessonAsync(lessonId, dto);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpDelete("lessons/{lessonId}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> DeleteLesson(int lessonId)
        {
            var success = await _lessonService.DeleteLessonAsync(lessonId);
            if (!success)
                return NotFound(new { message = $"Lesson with ID {lessonId} not found." });

            return Ok(new { message = $"Lesson with ID {lessonId} deleted successfully." });
        }

        // ---------- Quizzes ----------
        [HttpPost("lessons/{lessonId}/quiz")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> CreateQuiz(int lessonId, [FromBody] CreateQuizDto dto)
        {
            var result = await _quizService.CreateQuizAsync(lessonId, dto);
            return Ok(result);
        }

        [HttpGet("quiz/{quizId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetQuiz(int quizId)
       {
        var result = await _quizService.GetQuizAsync(quizId);
        return result == null ? NotFound() : Ok(result);
       }

    }
};