using Neo.Data;
using Neo.Models;
using Neo.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Neo.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;
        private readonly ILogger<AdminService> _logger;

        public AdminService(ApplicationDbContext context, IUserService userService, ILogger<AdminService> logger)
        {
            _context = context;
            _userService = userService;
            _logger = logger;
        }

        // ✅ ADMIN LOGIN
        public async Task<(bool Success, string Message, string Token)> AdminLoginAsync(AdminLoginDto dto)
        {
            var admin = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email == dto.Email && u.Role == "Admin");

            if (admin == null || !BCrypt.Net.BCrypt.Verify(dto.Password, admin.PasswordHash))
                return (false, "Invalid admin credentials.", null);

            var token = await _userService.GenerateJwtTokenAsync(admin);
            return (true, "Admin login successful.", token);
        }

        // ✅ GET ALL UNAPPROVED TEACHERS
        public async Task<IEnumerable<User>> GetPendingTeachersAsync()
        {
            return await _context.Users
                .Where(u => u.Role == "Teacher" && !u.IsApproved)
                .ToListAsync();
        }

        // ✅ APPROVE TEACHER
        public async Task<bool> ApproveTeacherAsync(Guid teacherId)
        {
            var teacher = await _context.Users.FirstOrDefaultAsync(u => u.Id == teacherId && u.Role == "Teacher");
            if (teacher == null) return false;

            teacher.IsApproved = true;
            await _context.SaveChangesAsync();

            _logger.LogInformation($"✅ Teacher approved: {teacher.FullName} ({teacher.Email})");
            return true;
        }
    }
}
