using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Neo.Models;

namespace Neo.BLL
{
    public interface ICertificateService
    {
        Task<Certificate> IssueCertificateAsync(Guid userId, int courseId);   // ✅ FIXED
        Task<Certificate> GetCertificateByIdAsync(int id);
        Task<IEnumerable<Certificate>> GetCertificatesByUserAsync(Guid userId);   // ✅ FIXED
        Task<Certificate> VerifyCertificateAsync(string code);
    }
}
