using System;
using System.ComponentModel.DataAnnotations;

namespace Neo.DTO
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }

        // ✅ BirthDate is now nullable, so users can leave it empty
        public DateTime? BirthDate { get; set; }

        [MaxLength(50)]
        public string Gender { get; set; }

        [Phone]
        [MaxLength(20)]
        public string PhoneNumber { get; set; }

        // Default role is "Student" if not provided
        [Required]
        [RegularExpression("^(Student|Teacher|Admin)$", ErrorMessage = "Invalid role.")]
        public string Role { get; set; } = "Student";
    }
}
