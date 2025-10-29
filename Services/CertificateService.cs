using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Neo.Data;
using Neo.Models;

namespace Neo.BLL
{
    public class CertificateService : ICertificateService
    {
        private readonly ApplicationDbContext _context;

        public CertificateService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Certificate> IssueCertificateAsync(Guid userId, int courseId)   // ✅ FIXED
        {
            var cert = new Certificate
            {
                UserId = userId,
                CourseId = courseId,
                CertificateCode = Guid.NewGuid().ToString()
            };

            _context.Certificates.Add(cert);
            await _context.SaveChangesAsync();
            return cert;
        }

        public async Task<Certificate> GetCertificateByIdAsync(int id)
        {
            return await _context.Certificates
                .Include(c => c.User)
                .Include(c => c.Course)
                .FirstOrDefaultAsync(c => c.CertificateId == id);
        }

        public async Task<IEnumerable<Certificate>> GetCertificatesByUserAsync(Guid userId)   // ✅ FIXED
        {
            return await _context.Certificates
                .Where(c => c.UserId == userId)
                .Include(c => c.Course)
                .ToListAsync();
        }

        public async Task<Certificate> VerifyCertificateAsync(string code)
        {
            return await _context.Certificates
                .Include(c => c.User)
                .Include(c => c.Course)
                .FirstOrDefaultAsync(c => c.CertificateCode == code);
        }
    }
}
