using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Neo.BLL;
using Neo.DTO;
using System;
using System.Threading.Tasks;

namespace Neo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CertificateController : ControllerBase
    {
        private readonly ICertificateService _certificateService;

        public CertificateController(ICertificateService certificateService)
        {
            _certificateService = certificateService;
        }

        // 🟢 Issue certificate — only Teacher can issue to Student
        [HttpPost("issue")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> IssueCertificate([FromBody] IssueCertificateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid certificate issue data." });

            var result = await _certificateService.IssueCertificateAsync(dto.UserId, dto.CourseId);
            if (result == null)
                return BadRequest(new { message = "Certificate could not be issued. Ensure course and student exist." });

            return Ok(new { message = "Certificate issued successfully.", data = result });
        }

        // 🟢 Get certificate by ID — both Student and Teacher can view
        [HttpGet("{id}")]
        [Authorize(Roles = "Student,Teacher")]
        public async Task<IActionResult> GetCertificate(int id)
        {
            var cert = await _certificateService.GetCertificateByIdAsync(id);
            if (cert == null)
                return NotFound(new { message = $"Certificate with ID {id} not found." });

            return Ok(cert);
        }

        // 🟢 Get all certificates for a user — Teacher can check any student's certs; Student can see their own
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "Student,Teacher")]
        public async Task<IActionResult> GetUserCertificates(Guid userId)
        {
            var certs = await _certificateService.GetCertificatesByUserAsync(userId);
            if (certs == null || certs.Count() == 0)
                return NotFound(new { message = "No certificates found for this user." });

            return Ok(certs);
        }

        // 🟢 Verify certificate by unique code — public access (no login needed)
        [HttpGet("verify/{code}")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyCertificate(string code)
        {
            var cert = await _certificateService.VerifyCertificateAsync(code);
            if (cert == null)
                return NotFound(new { message = "Certificate not found or invalid." });

            return Ok(cert);
        }
    }
}
