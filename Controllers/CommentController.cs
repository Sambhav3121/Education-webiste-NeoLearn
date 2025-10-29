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
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        // ✅ Add Comment (Teacher or Student)
        [HttpPost("add")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<IActionResult> AddComment([FromBody] CreateCommentDto dto)
        {
            var userId = Guid.Parse(User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")!.Value);
            var comment = await _commentService.AddCommentAsync(dto, userId);
            return Ok(comment);
        }

        // ✅ Get all comments for a lesson
        [HttpGet("lesson/{lessonId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetComments(int lessonId)
        {
            var comments = await _commentService.GetCommentsByLessonAsync(lessonId);
            return Ok(comments);
        }

        // ✅ Delete own comment
        [HttpDelete("{id}")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var userId = Guid.Parse(User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")!.Value);
            var result = await _commentService.DeleteCommentAsync(id, userId);

            if (!result)
                return NotFound("Comment not found or you don’t have permission.");

            return Ok("Comment deleted successfully.");
        }
    }
}
