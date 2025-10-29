using Neo.DTO;
using Neo.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Neo.Services
{
    public interface IAdminService
    {
        Task<(bool Success, string Message, string Token)> AdminLoginAsync(AdminLoginDto dto);

        Task<IEnumerable<User>> GetPendingTeachersAsync();

        Task<bool> ApproveTeacherAsync(Guid id);
    }
}
