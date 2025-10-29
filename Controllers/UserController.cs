using Neo.DTO;
using Neo.Models;
using Neo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using System.Security.Claims;

namespace Neo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAdminService _adminService;

        public UserController(IUserService userService, IAdminService adminService)
        {
            _userService = userService;
            _adminService = adminService;
        }

        // =======================================
        // 👤 USER SECTION
        // =======================================

        // ✅ REGISTER USER
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid registration data." });

            try
            {
                var user = await _userService.RegisterUserAsync(registerDto);
                var token = await _userService.GenerateJwtTokenAsync(user);

                return Ok(new
                {
                    status = "Success",
                    message = "Registration successful.",
                    userId = user.Id,
                    fullName = user.FullName,
                    role = user.Role,
                    token
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Email already registered", StringComparison.OrdinalIgnoreCase))
                    return BadRequest(new { message = "Email is already registered. Please log in instead." });

                if (ex.Message.Contains("DateTime", StringComparison.OrdinalIgnoreCase))
                    return BadRequest(new { message = "Invalid birth date format. Please select a valid date." });

                return StatusCode(500, new
                {
                    status = "Error",
                    message = "Registration failed. " + ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        // ✅ LOGIN USER
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid login data." });

            try
            {
                var user = await _userService.LoginUserAsync(loginDto);
                var token = await _userService.GenerateJwtTokenAsync(user);

                return Ok(new
                {
                    status = "Success",
                    message = "Login successful.",
                    userId = user.Id,
                    fullName = user.FullName,
                    role = user.Role,
                    token
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Unexpected login error: " + ex.Message });
            }
        }

        // ✅ LOGOUT USER
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new { status = "Success", message = "Logged out successfully." });
        }

        // ✅ GET PROFILE
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userIdStr))
                return Unauthorized();

            var profile = await _userService.GetUserProfileAsync(Guid.Parse(userIdStr));
            if (profile == null) return NotFound();

            return Ok(profile);
        }

        // ✅ EDIT PROFILE
        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> EditUserProfile([FromBody] EditUserProfileDto editDto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized(new { status = "Error", message = "User not authenticated." });

            try
            {
                var updatedProfile = await _userService.EditUserProfileAsync(Guid.Parse(userIdStr), editDto);
                return Ok(new
                {
                    status = "Success",
                    message = "Profile updated successfully.",
                    data = updatedProfile
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // =======================================
        // 🔐 ADMIN SECTION
        // =======================================

        // ✅ ADMIN LOGIN
        [HttpPost("admin-login")]
        [AllowAnonymous]
        public async Task<IActionResult> AdminLogin([FromBody] AdminLoginDto dto)
        {
            var result = await _adminService.AdminLoginAsync(dto);
            if (!result.Success) return Unauthorized(new { message = result.Message });
            return Ok(new { token = result.Token, message = "Admin login successful." });
        }

        // ✅ GET PENDING TEACHERS
        [HttpGet("pending-teachers")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingTeachers()
        {
            var teachers = await _adminService.GetPendingTeachersAsync();
            return Ok(teachers);
        }

        // ✅ VERIFY TEACHER
        [HttpPut("verify-teacher/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> VerifyTeacher(Guid id)
        {
            var success = await _adminService.ApproveTeacherAsync(id);
            if (!success) return NotFound(new { message = "Teacher not found or already approved." });
            return Ok(new { message = "Teacher verified successfully." });
        }
    }
}
