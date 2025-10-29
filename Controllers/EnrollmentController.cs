using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Neo.BLL;
using Neo.DTO;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Neo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        // Enroll a student in a course
        [HttpPost("enroll")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Enroll([FromBody] CreateEnrollmentDto dto)
        {
            // Get userId from JWT claims
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim.Value);  // <-- parse to Guid

            var enrollment = await _enrollmentService.EnrollAsync(userId, dto);
            if (enrollment == null) return BadRequest("Already enrolled or invalid course.");
            return Ok(enrollment);
        }

        // Get all enrollments for the logged-in student
        [HttpGet("my-enrollments")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyEnrollments()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim.Value);  // <-- parse to Guid

            var enrollments = await _enrollmentService.GetEnrollmentsForUserAsync(userId);
            return Ok(enrollments);
        }

        [HttpDelete("{enrollmentId}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> DeleteEnrollment(int enrollmentId)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized(new { message = "User is not authorized." });

            if (!Guid.TryParse(userIdClaim.Value, out var userId))
                return BadRequest(new { message = "Invalid user ID format." });

            var result = await _enrollmentService.DeleteEnrollmentAsync(enrollmentId, userId);

            if (!result)
                return NotFound(new { message = "Enrollment not found or you are not authorized to delete it." });


            return Ok(new { message = "Enrollment deleted successfully." });
        }
    }
}
