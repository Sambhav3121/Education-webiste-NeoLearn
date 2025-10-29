using Neo.DTO;
using Neo.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Neo.BLL
{
    public interface ICommentService
    {
        Task<Comment> AddCommentAsync(CreateCommentDto dto, Guid userId);
        Task<IEnumerable<Comment>> GetCommentsByLessonAsync(int lessonId);
        Task<bool> DeleteCommentAsync(int id, Guid userId);
    }
}
