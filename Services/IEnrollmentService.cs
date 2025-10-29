using Neo.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Neo.BLL
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> EnrollAsync(Guid userId, CreateEnrollmentDto dto);
        Task<List<EnrollmentDto>> GetEnrollmentsForUserAsync(Guid userId);
        Task<bool> DeleteEnrollmentAsync(int enrollmentId, Guid userId);
    }
}
