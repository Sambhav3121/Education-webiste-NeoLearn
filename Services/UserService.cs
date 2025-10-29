using Neo.Models;
using Neo.DTO;
using Neo.Data;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Neo.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtSecurityDto _jwtSettings;
        private readonly ILogger<UserService> _logger;

        public UserService(ApplicationDbContext context, IOptions<JwtSecurityDto> jwtSettings, ILogger<UserService> logger)
        {
            _context = context;
            _jwtSettings = jwtSettings.Value;
            _logger = logger;
        }

        // ✅ REGISTRATION
        public async Task<User> RegisterUserAsync(RegisterDto registerDto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == registerDto.Email.ToLower());
            if (existingUser != null)
                throw new Exception("Email already registered.");

            var role = registerDto.Role switch
            {
                "Teacher" => "Teacher",
                "Admin" => "Admin",
                _ => "Student"
            };

            var user = new User
            {
                Id = Guid.NewGuid(),
                FullName = registerDto.FullName?.Trim(),
                Email = registerDto.Email?.Trim().ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password?.Trim()),
                Address = registerDto.Address?.Trim(),
                BirthDate = registerDto.BirthDate.HasValue
                    ? DateTime.SpecifyKind(registerDto.BirthDate.Value, DateTimeKind.Utc)
                    : null,
                Gender = registerDto.Gender,
                PhoneNumber = registerDto.PhoneNumber?.Trim(),
                Role = role,

                // 🔐 Teachers require admin approval before accessing teacher features
                IsApproved = role != "Teacher"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"✅ New user registered: {user.FullName} ({user.Role}) Approved={user.IsApproved}");
            return user;
        }

        // ✅ LOGIN
        public async Task<User> LoginUserAsync(LoginDto loginDto)
        {
            var email = loginDto.Email?.Trim().ToLower();
            var password = loginDto.Password?.Trim();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
            if (user == null)
                throw new UnauthorizedAccessException("User not found.");

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid password.");

            // Normalize old data (Instructor → Teacher)
            if (user.Role == "Instructor")
            {
                user.Role = "Teacher";
                await _context.SaveChangesAsync();
            }

            // 🚫 Prevent unapproved teachers from logging into teacher dashboard
            if (user.Role == "Teacher" && !user.IsApproved)
                throw new UnauthorizedAccessException("Your account is pending admin approval.");

            return user;
        }

        // ✅ TOKEN GENERATION
        public async Task<string> GenerateJwtTokenAsync(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role ?? "Student"),
                new Claim("FullName", user.FullName ?? "")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ✅ LOGOUT (no persistent state)
        public async Task LogoutUserAsync(Guid userId)
        {
            await Task.CompletedTask;
        }

        // ✅ PROFILE FETCH
        public async Task<UserProfileDto> GetUserProfileAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found.");

            return new UserProfileDto
            {
                Id = user.Id.ToString(),
                FullName = user.FullName,
                Email = user.Email,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber,
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                Role = user.Role
            };
        }

        // ✅ PROFILE EDIT
        public async Task<UserProfileDto> EditUserProfileAsync(Guid userId, EditUserProfileDto editDto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found.");

            user.FullName = editDto.FullName?.Trim() ?? user.FullName;
            user.Address = editDto.Address?.Trim() ?? user.Address;
            user.PhoneNumber = editDto.PhoneNumber?.Trim() ?? user.PhoneNumber;
            user.BirthDate = editDto.BirthDate.HasValue
                ? DateTime.SpecifyKind(editDto.BirthDate.Value, DateTimeKind.Utc)
                : user.BirthDate;
            user.Gender = editDto.Gender ?? user.Gender;

            await _context.SaveChangesAsync();

            return new UserProfileDto
            {
                Id = user.Id.ToString(),
                FullName = user.FullName,
                Email = user.Email,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber,
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                Role = user.Role
            };
        }

        // ✅ GET ALL USERS
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }
    }
}
